using UnityEngine;
using static WegInside.EditorTools.IndustrialMotorBuilder;
using static WegInside.EditorTools.MotorMeshBuilder;

namespace WegInside.EditorTools
{
    static class W50ModelGenerator
    {
        const string Family = "W50";

        public static GameObject Generate()
        {
            var motor = new IndustrialMotorBuilder(Family,"#1F5A78","#18405A");
            try
            {
                Housing(motor);
                Base(motor);
                motor.Stator(2.02f,1.016f,.777f,new(-3.55f,.29f,0),new(-2.65f,2.60f,.82f),Family);
                motor.Rotor(1.89f,.745f,.244f,new(3.82f,.38f,0),Family,true);
                motor.Shaft(-2.44f,2.16f,-1.56f,1.57f,.175f,new(-.45f,3.46f,-2.48f),Family);
                var bearings = Child(motor.Root,"Bearings");
                motor.Bearing(bearings,true,-1.56f,.208f,.401f,new(-3.6f,-.48f,1.03f),Family);
                motor.Bearing(bearings,false,1.57f,.208f,.401f,new(1.89f,-.44f,-1.77f),Family);
                var shields = Child(motor.Root,"EndShields");
                Shield(motor,shields,true);
                Shield(motor,shields,false);
                Ventilation(motor);
                motor.Terminal(new(-.31f,1.20f,.49f),Quaternion.Euler(-36,180,0),new(1.30f,.54f,1.04f),new(1.86f,2.51f,2.17f),Family);
                motor.Sensors(1.16f,1.53f,.94f,new(1.17f,1.08f,2.12f),Family);
                return motor.Save();
            }
            finally { Object.DestroyImmediate(motor.Root.gameObject); }
        }

        static void Housing(IndustrialMotorBuilder motor)
        {
            var housing = motor.Part("Housing","housing","Carcaça","Carcaça de ferro fundido","Estrutura e refrigeração",
                "Carcaça robusta do W50 B3D, com anéis de registro e regiões reforçadas para montagem horizontal.",
                "Protege, apoia e mantém alinhado o conjunto eletromecânico.",
                "A rigidez do ferro fundido reduz a deformação e a vibração sob carga.",default,default,true);
            var shell = new MotorMeshBuilder();
            shell.Lathe(default,72,new(-1.47f,1.035f),new(-1.47f,1.19f),new(-1.41f,1.245f),new(-1.28f,1.245f),
                new(-1.22f,1.102f),new(1.22f,1.102f),new(1.28f,1.245f),new(1.41f,1.245f),new(1.47f,1.19f),
                new(1.47f,1.035f),new(1.39f,1.027f),new(-1.39f,1.027f),new(-1.47f,1.035f));
            motor.Geometry(housing,"Corpo oco",motor.Paint,shell,true);
            var castings = new MotorMeshBuilder();
            castings.Box(new(-.31f,1.015f,.355f),new(1.11f,.27f,.76f),.065f,Quaternion.Euler(24,0,0));
            castings.Box(new(.39f,.89f,-.71f),new(.63f,.26f,.47f),.063f,Quaternion.Euler(-34,0,0));
            foreach (float x in new[] {-1.34f,1.34f})
                for (int i = 0; i < 9; i++)
                {
                    float a = (i+.5f)*Tau/9;
                    castings.Box(Polar(x,1.249f,a),new(.18f,.15f,.19f),.032f,Quaternion.AngleAxis(a*Mathf.Rad2Deg,Vector3.right));
                }
            motor.Geometry(housing,"Registros e suporte da caixa",motor.Paint,castings,true);
            motor.Eyes(housing,new[] { (new Vector3(-1.09f,1.23f,.33f),Quaternion.Euler(0,88,0)),
                (new Vector3(1f,1.23f,-.3f),Quaternion.Euler(0,88,0)) },.095f);

            var fins = motor.Part("CoolingFins","cooling-fins","Carcaça","Aletas longitudinais","Refrigeração IC411",
                "Fileiras próximas de aletas integradas à carcaça fundida na peça industrial.",
                "Aumentam a superfície em contato com o ar impulsionado pelo ventilador externo.",
                "A distribuição das aletas ajuda a dissipar calor ao longo da carcaça.",default,new(.80f,1.03f,-3.40f),true);
            var finMesh = new MotorMeshBuilder();
            for (int i = 0; i < 46; i++)
            {
                float a = Tau*i/46;
                if (a > 2.53f && a < 3.75f) continue;
                var rotation = Quaternion.AngleAxis(a*Mathf.Rad2Deg,Vector3.right);
                bool acrossBox = a > .24f && a < .88f;
                if (acrossBox)
                {
                    finMesh.Box(Polar(-1.12f,1.16f,a),new(.31f,.191f,.049f),.019f,rotation);
                    finMesh.Box(Polar(.69f,1.16f,a),new(1.12f,.191f,.049f),.019f,rotation);
                }
                else finMesh.Box(Polar(0,1.165f,a),new(2.54f,.207f,.052f),.02f,rotation);
            }
            motor.Geometry(fins,"Aletas fundidas",motor.Paint,finMesh,true);
            motor.Plate(fins,new(.18f,.11f,1.28f),Family,true);
        }

        static void Base(IndustrialMotorBuilder motor)
        {
            var part = motor.Part("MountingBase","mounting-base","Base estrutural","Base de fixação reforçada","Estrutura",
                "Pés e travessas da carcaça horizontal B3D. As aberturas laterais mostram a construção nervurada da fundição.",
                "Sustenta o motor e permite fixá-lo e alinhá-lo à máquina acionada.",
                "A base transmite esforços ao apoio e limita deslocamentos em operação.",default,new(-.20f,.10f,3.20f),true);
            var frame = new MotorMeshBuilder();
            foreach (int side in new[] {-1,1})
            {
                foreach (float x in new[] {-1.14f,1.14f})
                {
                    frame.MountPad(new(x,-1.48f,side*1.04f),.16f,.279f,.088f);
                    frame.Box(new(x,-1.16f,side*.88f),new(.31f,.66f,.23f),.038f,Quaternion.Euler(side*23,0,0));
                }
                frame.Box(new(0,-1.462f,side*1.04f),new(1.83f,.191f,.39f),.04f);
                frame.Box(new(0,-1.014f,side*.844f),new(2.44f,.19f,.25f),.045f);
                foreach (float x in new[] {-.54f,0,.54f})
                    frame.Box(new(x,-1.23f,side*.956f),new(.18f,.46f,.25f),.037f,Quaternion.Euler(side*24,0,x*12));
            }
            motor.Geometry(part,"Longarinas com vãos",motor.Paint,frame,true);
            var ties = new MotorMeshBuilder();
            foreach (float x in new[] {-1.095f,1.095f})
                ties.Box(new(x,-1.395f,0),new(.24f,.14f,2.17f),.033f);
            motor.Geometry(part,"Travessas",motor.Edge,ties);
        }

        static void Shield(IndustrialMotorBuilder motor, Transform assembly, bool front)
        {
            var part = motor.Part(front ? "FrontEndShield" : "RearEndShield",front ? "front-shield" : "rear-shield","Tampas",
                front ? "Tampa dianteira aletada" : "Tampa traseira isolada","Estrutura e apoio",
                front ? "Tampa do lado acionado com nervuras radiais e região central aletada junto ao mancal."
                    : "Fechamento traseiro com assento de apoio e isolamento do mancal representado.",
                "Fecha a carcaça e posiciona o rolamento em relação ao eixo.",
                front ? "As aletas locais favorecem a dissipação de calor nas proximidades do mancal."
                    : "O isolamento reduz a passagem de correntes pelo apoio traseiro.",new(front ? -1.56f : 1.57f,0,0),
                front ? new(-3.93f,.58f,-1.65f) : new(1.69f,.08f,2.08f),true,parent:assembly);
            var shape = new MotorMeshBuilder();
            shape.Lathe(default,72,new(-.23f,.397f),new(-.23f,.46f),new(-.174f,.51f),new(-.107f,1.104f),new(-.09f,1.204f),
                new(-.035f,1.232f),new(.029f,1.232f),new(.079f,1.192f),new(.079f,.431f),new(.015f,.397f),new(-.23f,.397f));
            if (!front) part.localRotation = Quaternion.Euler(0,180,0);
            motor.Geometry(part,"Tampa fundida",motor.Paint,shape,true);
            var ribs = new MotorMeshBuilder();
            RadialRibs(ribs,front ? 24 : 12,-.15f,.846f,new(.117f,.544f,.047f),.018f,front ? -8 : -5);
            if (front) RadialRibs(ribs,22,-.259f,.54f,new(.09f,.20f,.033f),.011f,-12);
            motor.Geometry(part,"Nervuras radiais",motor.Paint,ribs,true);
            var hardware = new MotorMeshBuilder();
            for (int i = 0; i < 10; i++) hardware.Pin(-.14f,.107f,.052f,.015f,6,Polar(0,1.125f,i*Tau/10));
            hardware.Ring(-.243f,.065f,.213f,.395f,.023f,48);
            motor.Geometry(part,"Parafusos e vedação",front ? motor.Steel : motor.Dark,hardware);
        }

        static void Ventilation(IndustrialMotorBuilder motor)
        {
            var deflector = motor.Part("FrontAirDeflector","air-deflector","Ventilação","Defletores dianteiros","Refrigeração IC411",
                "Par de defletores fundidos junto às aletas da tampa dianteira do W50.",
                "Direciona o fluxo externo ao redor do mancal.","Favorece o resfriamento do rolamento no lado acionado.",
                new(-1.756f,0,0),new(-2.18f,.33f,2.40f),true);
            var arcs = new MotorMeshBuilder();
            foreach (int side in new[] {-1,1})
            {
                var path = new Vector3[25];
                for (int i = 0; i < path.Length; i++)
                {
                    float angle = (side > 0 ? 0 : Mathf.PI) - 1.175f + i*2.35f/(path.Length-1);
                    path[i] = Polar(-.052f,.923f+.11f*Mathf.Sin(Mathf.PI*i/(path.Length-1)),angle);
                }
                arcs.Tube(path,.094f,10);
                foreach (int i in new[] {0,12,24}) arcs.Box(path[i]+Vector3.right*.074f,new(.171f,.13f,.13f),.027f);
            }
            motor.Geometry(deflector,"Guias curvas",motor.Paint,arcs,true);

            var ducts = motor.Part("InternalVentilation","internal-air","Ventilação","Dutos internos da carcaça","Refrigeração IC411",
                "Canais laterais didáticos que fecham o circuito interno com as passagens axiais no rotor.",
                "Recolhem o ar interno de uma extremidade e conduzem seu retorno dentro do invólucro fechado.",
                "A circulação favorece a distribuição de temperatura sem admitir o ar do ambiente.",default,new(.85f,1.12f,-2.47f));
            var ductMesh = new MotorMeshBuilder();
            foreach (int side in new[] {-1,1})
            {
                var center = new Vector3(0,-.63f,side*.81f);
                foreach (float y in new[] {-.07f,.07f}) ductMesh.Box(center+Vector3.up*y,new(2.51f,.034f,.15f),.012f);
                foreach (float z in new[] {-.071f,.071f}) ductMesh.Box(center+Vector3.forward*z,new(2.51f,.15f,.033f),.012f);
            }
            motor.Geometry(ducts,"Canais com boca aberta",motor.Steel,ductMesh,true);

            var fan = motor.Part("CoolingFan","fan","Ventilação","Ventilador externo","Refrigeração IC411",
                "Ventilador externo montado na ponta traseira do eixo, sob carenagem defletora.",
                "Aspira o ar externo pela grade e o direciona pelas aletas longitudinais.",
                "A ventilação externa retira calor da carcaça fechada.",new(1.967f,0,0),new(2.76f,.61f,-1.73f),rotates:true);
            motor.Fan(fan,.985f,.179f,11,motor.Edge,true);

            var cover = motor.Part("FanCover","fan-cover","Ventilação","Proteção do ventilador","Refrigeração IC411",
                "Carenagem defletora fundida com grade traseira e saída periférica em direção à carcaça.",
                "Protege o ventilador e conduz o ar ao longo das aletas.",
                "As aberturas preservam o fluxo e limitam contato com o conjunto girante.",new(1.82f,0,0),new(3.56f,.16f,.48f),true);
            var coverMesh = new MotorMeshBuilder();
            coverMesh.Lathe(default,72,new(-.18f,1.194f),new(-.18f,1.258f),new(-.116f,1.303f),new(.187f,1.303f),
                new(.30f,1.27f),new(.424f,1.13f),new(.457f,1.018f),new(.398f,1.006f),new(.339f,1.116f),
                new(.202f,1.23f),new(-.125f,1.231f),new(-.18f,1.194f));
            motor.Geometry(cover,"Carenagem curva",motor.Paint,coverMesh,true);
            var grill = new MotorMeshBuilder();
            for (int i = 1; i <= 11; i++)
            {
                float r = .089f*i;
                grill.Ring(.422f,.042f,r-.015f,r+.015f,.006f,48);
            }
            RadialRibs(grill,10,.413f,.52f,new(.047f,1.00f,.039f),.011f);
            motor.Geometry(cover,"Grade concêntrica",motor.Edge,grill,true);
        }
    }
}
