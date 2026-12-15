using UnityEngine;
using UnityEngine.InputSystem;

namespace ProjectDoll
{
    public sealed class TacticalHUD : MonoBehaviour
    {
        [SerializeField] Scenario startingScenario = Scenario.Skills;
        [SerializeField] bool stationaryEnemy;
        TurnManager game;
        Scenario scenario;
        bool selected;
        float enemyTime;
        Vector2 pointer;
        GUIStyle label;

        static readonly Color Mint = RGB(0x61efcc), Coral = RGB(0xff817e), Ink = RGB(0x0b111c),
            Muted = RGB(0xa9bdd2), Violet = RGB(0xc4acff), Panel = RGB(0x162235);
        static Color RGB(int n) => new Color32((byte)(n >> 16), (byte)(n >> 8), (byte)n, 255);
        static float Scale => Mathf.Min(Screen.width / 1160f, Screen.height / 740f);
        static Vector2 Offset => (new Vector2(Screen.width, Screen.height) - new Vector2(1160,740) * Scale) / 2;
        static Rect Tab(int index) => new Rect(32+index*208,18,202,42);
        static Rect Row(int index) => new Rect(700,330+index*53,428,46);
        static readonly Rect Undo = new Rect(700,550,208,42), Wait = new Rect(920,550,208,42),
            Fixed = new Rect(700,601,208,42), Reset = new Rect(920,601,208,42);
        static readonly string[] Names = { "Movimiento", "Combate", "Habilidades" };

        void Awake() => StartMap(startingScenario, stationaryEnemy);

        void StartMap(Scenario next, bool stationary)
        {
            scenario = next;
            game = new TurnManager(next, stationary);
            selected = true;
        }

        GridCell Hovered => new GridCell(Mathf.FloorToInt((pointer.x-32)/62), Mathf.FloorToInt((pointer.y-76)/62));

        void Update()
        {
            if (game.State == Phase.Enemy && Time.unscaledTime >= enemyTime)
            {
                game.EnemyTurn();
                selected = game.State == Phase.Player;
                return;
            }
            var mouse = Mouse.current;
            if (mouse == null || Scale <= 0) return;
            var p = mouse.position.ReadValue();
            pointer = (new Vector2(p.x, Screen.height - p.y) - Offset) / Scale;
            if (mouse.rightButton.wasPressedThisFrame) selected = false;
            if (!mouse.leftButton.wasPressedThisFrame) return;
            for (int i=0; i<Names.Length; i++)
                if (Tab(i).Contains(pointer)) { StartMap((Scenario)i, game.Stationary); return; }
            if (Reset.Contains(pointer)) { StartMap(scenario, game.Stationary); return; }
            if (game.State != Phase.Player) return;
            if (Fixed.Contains(pointer)) game.ToggleStationary();
            else if (Undo.Contains(pointer)) { game.UndoMove(); selected = true; }
            else if (Wait.Contains(pointer)) game.EndTurn();
            else if (Hovered.Equals(game.Ally.Position)) selected = true;
            else if (!selected) return;
            else if (Row(0).Contains(pointer) || Hovered.Equals(game.Enemy.Position)) game.Attack();
            else if (Row(1).Contains(pointer)) game.Use(Skill.Pulse);
            else if (Row(2).Contains(pointer)) game.Use(Skill.Guard);
            else if (Row(3).Contains(pointer)) game.Use(Skill.Recover);
            else game.Move(Hovered);
            if (game.State != Phase.Player)
            {
                selected = false;
                enemyTime = Time.unscaledTime + 0.75f;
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
            Fill(rect, bright ? Mint : enabled ? RGB(0x243650) : Panel);
            Text(rect, caption, 16, bright ? Ink : enabled ? Color.white : Muted, true);
        }

        void Status(Unit unit, string name, int x, Color color)
        {
            Text(new Rect(x,110,205,30),name+"   "+unit.HP+"/"+unit.MaxHP+" HP",17,color);
            Fill(new Rect(x,145,202,6),Panel);
            Fill(new Rect(x,145,202f*unit.HP/unit.MaxHP,6),color);
            Text(new Rect(x,157,205,26),"MOV "+unit.Move+"      ATQ "+unit.Damage,15,Muted);
        }

        void Board()
        {
            bool pulse = selected && Row(1).Contains(pointer);
            bool moving = selected && !game.Moved && !pulse;
            var route = moving ? game.Range.Route(Hovered) : null;
            for (int y=0; y<SandboxBoard.Size; y++)
            for (int x=0; x<SandboxBoard.Size; x++)
            {
                var cell = new GridCell(x,y);
                var r = new Rect(32+x*62,76+y*62,59,59);
                bool wall = !game.Grid.Walkable(cell);
                bool ally = game.Ally.HP > 0 && cell.Equals(game.Ally.Position);
                bool enemy = game.Enemy.HP > 0 && cell.Equals(game.Enemy.Position);
                Color tile = wall ? RGB(0x445065) : pulse && game.InPulseRange(cell) ? RGB(0x57408a) :
                    moving && game.Range.Contains(cell) ? RGB(0x175467) :
                    (x+y)%2 == 0 ? RGB(0x182435) : RGB(0x1c293c);
                Fill(r, r.Contains(pointer) ? Color.Lerp(tile,Color.white,0.19f) : tile);
                if (wall) Text(r,"//",23,Muted,true);
                if (route != null && route.Contains(cell))
                    Text(r,(route.IndexOf(cell)+1).ToString(),18,Mint,true);
                if (!ally && !enemy) continue;
                if ((ally && selected) || (enemy && selected && (pulse ? game.CanUse(Skill.Pulse) : game.CanAttack)))
                    Fill(r,Color.white);
                Fill(new Rect(r.x+4,r.y+4,51,51), ally ? Mint : Coral);
                Text(r,(ally ? "A" : "E") + "\n" + (ally ? game.Ally.HP : game.Enemy.HP),17,Ink,true);
            }
            string hint = game.State != Phase.Player ? game.Result : !selected ? "Selecciona A para actuar." :
                pulse ? "Violeta: alcance de Pulso. Atraviesa obstáculos." :
                game.Moved ? "Movimiento confirmado. Puedes deshacerlo antes de actuar." :
                "Turquesa: movimiento     /     //: obstáculo     /     Clic derecho: soltar";
            Text(new Rect(32,697,640,35),hint,15,pulse ? Violet : Muted);
        }

        void OnGUI()
        {
            if (game == null || Event.current.type != EventType.Repaint) return;
            if (label == null) label = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold };
            Fill(new Rect(0,0,Screen.width,Screen.height), Ink);
            var original = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(Offset, Quaternion.identity, new Vector3(Scale,Scale,1));
            for (int i=0; i<Names.Length; i++) Button(Tab(i),Names[i],true,i==(int)scenario);
            Board();
            bool playing = game.State == Phase.Player;
            string phase = playing ? "Tu turno" : game.State == Phase.Enemy ? "Turno enemigo" :
                game.State == Phase.Victory ? "Victoria" : "Derrota";
            Text(new Rect(700,15,430,32),"PROJECT D.O.L.L.    /    SIMULADOR",16,Muted);
            Text(new Rect(700,49,430,48),phase+"    /    "+game.Round.ToString("00"),29,
                playing || game.State == Phase.Victory ? Mint : Coral);
            Status(game.Ally,"A   Aliada",700,Mint);
            Status(game.Enemy,"E   Enemigo",924,Coral);
            Text(new Rect(700,193,430,30),"Energía   "+game.Energy+"/"+SkillRules.MaxEnergy+
                " EN      +1 por ronda",17,Violet);
            for (int i=0; i<SkillRules.MaxEnergy; i++)
                Fill(new Rect(700+i*72,230,68,7),i<game.Energy ? Violet : Panel);
            Text(new Rect(700,250,428,34),game.Result,16,Color.white);
            Text(new Rect(700,289,430,32),"DISTANCIA   "+game.Ally.Position.Distance(game.Enemy.Position)+
                "     /     Una acción por turno",15,Muted);
            Button(Row(0),"Atacar     /     "+game.Ally.Damage+" daño     /     Alcance 1",selected && game.CanAttack);
            Button(Row(1),"Pulso     /     "+SkillRules.PulseDamage+" daño a "+SkillRules.PulseRange+
                " casillas     /     "+SkillRules.Cost(Skill.Pulse)+" EN",selected && game.CanUse(Skill.Pulse));
            Button(Row(2),"Guardia     /     -"+SkillRules.GuardReduction+" daño recibido     /     "+
                SkillRules.Cost(Skill.Guard)+" EN",selected && game.CanUse(Skill.Guard));
            Button(Row(3),"Recuperar     /     +"+SkillRules.Healing+" HP     /     "+
                SkillRules.Cost(Skill.Recover)+" EN",selected && game.CanUse(Skill.Recover));
            Button(Undo,"Deshacer paso",playing && game.Moved);
            Button(Wait,"Terminar turno",playing);
            Button(Fixed, game.Stationary ? "Enemigo: fijo" : "Enemigo: móvil",playing,game.Stationary);
            Button(Reset,"Reiniciar",true);
            Text(new Rect(700,655,430,70),"El enemigo fijo ataca si estás a su lado.\nCambiar de prueba reinicia el combate.",15,Muted);
            GUI.matrix = original;
        }
    }
}
