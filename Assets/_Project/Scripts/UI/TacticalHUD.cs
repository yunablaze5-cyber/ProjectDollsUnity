using UnityEngine;
using UnityEngine.InputSystem;

namespace ProjectDoll
{
    public sealed class TacticalHUD : MonoBehaviour
    {
        TurnManager game = new TurnManager();
        bool selected;
        float enemyTime;
        Vector2 pointer;
        GUIStyle label;
        static readonly Rect Action = new Rect(712, 478, 342, 54);
        static readonly Rect Wait = new Rect(712, 545, 342, 48);
        static readonly Rect Reset = new Rect(712, 608, 342, 44);
        static readonly Color Mint = RGB(0x61efcc), Coral = RGB(0xff817e), Ink = RGB(0x0b111c);
        static Color RGB(int n) => new Color32((byte)(n >> 16), (byte)(n >> 8), (byte)n, 255);
        static float Scale => Mathf.Min(Screen.width / 1100f, Screen.height / 700f);
        static Vector2 Offset => (new Vector2(Screen.width, Screen.height) - new Vector2(1100,700) * Scale) / 2;

        void Update()
        {
            if (game.State == Phase.Enemy && Time.unscaledTime >= enemyTime) game.EnemyTurn();
            var mouse = Mouse.current;
            if (mouse == null || Scale <= 0) return;
            var p = mouse.position.ReadValue();
            pointer = (new Vector2(p.x, Screen.height - p.y) - Offset) / Scale;
            if (mouse.rightButton.wasPressedThisFrame) selected = false;
            if (!mouse.leftButton.wasPressedThisFrame) return;
            if (Reset.Contains(pointer)) { game = new TurnManager(); selected = false; return; }
            if (game.State != Phase.Player) return;
            var cell = new GridCell(Mathf.FloorToInt((pointer.x - 40)/62), Mathf.FloorToInt((pointer.y - 40)/62));
            if (Wait.Contains(pointer)) game.EndTurn();
            else if (cell.Equals(game.Ally.Position)) selected = true;
            else if (selected && (Action.Contains(pointer) || cell.Equals(game.Enemy.Position))) game.Attack();
            else if (selected) game.Move(cell);
            if (game.State != Phase.Player)
            {
                selected = false;
                enemyTime = Time.unscaledTime + 0.85f;
            }
        }

        static void Fill(Rect rect, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        void Text(Rect rect, string value, int size, Color color, bool center = false)
        {
            label.fontSize = size;
            label.normal.textColor = color;
            label.alignment = center ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft;
            GUI.Label(rect, value, label);
        }

        void Button(Rect rect, string caption, bool enabled, bool primary = false)
        {
            bool bright = enabled && (primary || rect.Contains(pointer));
            Fill(rect, bright ? Mint : RGB(0x202d40));
            Text(rect, caption, 17, bright ? Ink : enabled ? Color.white : RGB(0x8995aa), true);
        }

        void Status(Unit unit, string name, int y, Color color)
        {
            Text(new Rect(712,y,345,32), name + "     " + unit.HP + " / " + unit.MaxHP + " HP", 19, color);
            Fill(new Rect(712,y+39,342,6), RGB(0x28374c));
            Fill(new Rect(712,y+39,342f*unit.HP/unit.MaxHP,6), color);
            Text(new Rect(712,y+49,342,26), "Movimiento  " + unit.Move + "      Daño  " + unit.Damage, 15, Color.white);
        }

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;
            if (label == null) label = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold };
            Fill(new Rect(0,0,Screen.width,Screen.height), Ink);
            var original = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(Offset, Quaternion.identity, new Vector3(Scale,Scale,1));
            bool playing = game.State == Phase.Player;
            bool attack = selected && game.CanAttack;
            for (int y=0; y<GridManager.Size; y++)
            for (int x=0; x<GridManager.Size; x++)
            {
                var cell = new GridCell(x,y);
                var r = new Rect(40+x*62,40+y*62,59,59);
                bool wall = !game.Grid.Walkable(cell);
                bool ally = game.Ally.HP > 0 && cell.Equals(game.Ally.Position);
                bool enemy = game.Enemy.HP > 0 && cell.Equals(game.Enemy.Position);
                bool reachable = selected && !game.Moved && game.Range.Contains(cell);
                Color tile = wall ? RGB(0x445065) : reachable ? RGB(0x175467) :
                    (x+y)%2 == 0 ? RGB(0x182435) : RGB(0x1c293c);
                Fill(r, r.Contains(pointer) ? Color.Lerp(tile,Color.white,0.19f) : tile);
                if (wall) Text(r,"//",23,RGB(0x8694ab),true);
                if (!ally && !enemy) continue;
                if ((ally && selected) || (enemy && attack)) Fill(r,Color.white);
                Fill(new Rect(r.x+4,r.y+4,51,51), ally ? Mint : Coral);
                Text(r,(ally ? "A" : "E") + "\n" + (ally ? game.Ally.HP : game.Enemy.HP),17,Ink,true);
            }
            Text(new Rect(712,35,360,48),"PROJECT D.O.L.L.",31,Color.white);
            Text(new Rect(712,83,360,28),"PRUEBA TÁCTICA     /     RONDA " + game.Round.ToString("00"),15,Mint);
            string phase = playing ? "Tu turno" : game.State == Phase.Enemy ? "Turno enemigo" :
                game.State == Phase.Victory ? "Victoria" : "Derrota";
            Text(new Rect(712,120,360,45),phase,26,playing || game.State == Phase.Victory ? Mint : Coral);
            Status(game.Ally,"A   /   ALIADA",184,Mint);
            Status(game.Enemy,"E   /   ENEMIGO",278,Coral);
            string hint = !playing ? game.State == Phase.Enemy ? "El enemigo está actuando." : "Combate terminado." :
                !selected ? "Selecciona A para ver su alcance." : attack ? "Pulsa E para atacar y cerrar el turno." :
                game.Moved ? "Sin blanco adyacente. Termina el turno." : "Elige una casilla turquesa para moverte.";
            Text(new Rect(712,375,355,35),hint,16,Color.white);
            Text(new Rect(712,410,355,50),"//  Obstáculo     ·     Clic derecho para soltar\nAlcance de ataque de ambos lados: 1",14,RGB(0xb2c2d9));
            Button(Action,"Atacar",attack,true);
            Button(Wait,"Terminar turno",playing);
            Button(Reset,"Reiniciar combate",true);
            GUI.matrix = original;
        }
    }
}
