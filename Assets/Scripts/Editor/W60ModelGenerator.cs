using UnityEngine;
using static WegInside.EditorTools.IndustrialMotorBuilder;
using static WegInside.EditorTools.MotorMeshBuilder;

namespace WegInside.EditorTools
{
    static class W60ModelGenerator
    {
        const string Family = "W60 IC611";
        const string ExchangerId = "heat-exchanger";
        static readonly Vector3 ExchangerLift = new(0,2.85f,0);
        const float ExchangerCenter = 1.98f;

        public static GameObject Generate()
        {
            var motor = new IndustrialMotorBuilder("W60_IC611","#135D7D","#103D57");
            try
            {
                Housing(motor);
                Base(motor);
                motor.Stator(1.96f,.986f,.753f,new(-3.45f,.50f,0),new(2.46f,1.77f,2.32f),Family);
                motor.Rotor(1.80f,.724f,.246f,new(3.72f,.24f,0),Family);
                motor.Shaft(-2.39f,2.21f,-1.62f,1.50f,.176f,new(-.80f,1.44f,2.43f),Family);
                var bearings = Child(motor.Root,"Bearings");
                motor.Bearing(bearings,true,-1.62f,.209f,.376f,new(-3.07f,-.36f,-1.09f),Family);
                motor.Bearing(bearings,false,1.50f,.209f,.371f,new(2.17f,-.39f,1.58f),Family);
                Shield(motor,true);
                Shield(motor,false);
                Ventilation(motor);
                HeatExchanger(motor);
                motor.Terminal(new(.63f,.126f,-1.28f),Quaternion.Euler(-90,0,0),new(1.18f,.49f,.951f),new(.22f,.33f,-1.63f),Family);
                motor.Sensors(1.13f,1.46f,.911f,new(-.28f,.38f,2.49f),Family);
                return motor.Save();
            }
            finally { Object.DestroyImmediate(motor.Root.gameObject); }
        }

        static void Housing(IndustrialMotorBuilder motor)
        {
            var body = motor.Part("ModularHousing","housing","Carcaça","Carcaça modular","Estrutura",
                "Corpo reforçado do W60 horizontal, com paredes laterais, registros usinados e aberturas de comunicação com o módulo de refrigeração.",
                "Suporta os conjuntos eletromecânico e térmico.","A estrutura mantém o alinhamento do eixo e sustenta o trocador superior.",
                default,default,true);
            var frame = new MotorMeshBuilder();
            frame.Box(new(0,-.913f,0),new(2.79f,.155f,2.09f),.047f);
            foreach (int side in new[] {-1,1})
            {
                frame.Box(new(0,-.3f,side*1.059f),new(2.77f,1.19f,.145f),.043f);
                frame.Box(new(0,.94f,side*1.071f),new(2.86f,.36f,.164f),.039f);
                frame.Box(new(0,.365f,side*1.059f),new(2.77f,.25f,.15f),.043f);
                for (int i = 0; i < 4; i++)
                    frame.Box(new(-1.2f+i*.80f,.655f,side*1.08f),new(.13f,.49f,.14f),.028f,Quaternion.Euler(0,0,8));
                foreach (float x in new[] {-1.29f,1.29f})
                    frame.Box(new(x,-.026f,side*1.074f),new(.19f,1.89f,.23f),.038f);
            }
            foreach (float x in new[] {-.73f,0,.73f})
                frame.Box(new(x,1.039f,0),new(.167f,.16f,2.067f),.036f);
            motor.Geometry(body,"Estrutura e janelas",motor.Paint,frame,true);
            var mount = new MotorMeshBuilder();
            mount.Box(new(.63f,.126f,-1.14f),new(1.10f,.63f,.19f),.049f);
            foreach (float x in new[] {-1.31f,1.31f}) mount.Ring(x,.216f,.963f,1.085f,.018f,56);
            motor.Geometry(body,"Flanges e registros",motor.Edge,mount,true);
            motor.Eyes(body,new[] { (new Vector3(-1.16f,.71f,-1.19f),Quaternion.Euler(0,63,0)),
                (new Vector3(1.13f,.71f,1.19f),Quaternion.Euler(0,-63,0)) },.092f);

            var service = motor.Part("ServicePanels","service-panels","Carcaça","Painéis de inspeção","Manutenção",
                "Tampas laterais de acesso ao interior, em posições aproximadas conforme a vista explodida WEG.",
                "Fecham as janelas de inspeção quando a máquina opera.","Permitem inspecionar regiões internas durante manutenções programadas.",
                default,new(-.77f,.41f,-2.38f),true);
            var panels = new MotorMeshBuilder();
            var bolts = new MotorMeshBuilder();
            foreach (int side in new[] {-1,1})
                foreach (float x in new[] {-.80f,0,.80f})
                {
                    panels.Box(new(x,.63f,side*1.119f),new(.77f,.435f,.103f),.028f);
                    panels.Box(new(x,.63f,side*1.178f),new(.367f,.176f,.043f),.013f);
                    foreach (float dx in new[] {-.30f,.30f}) foreach (float y in new[] {.49f,.77f})
                        bolts.Box(new(x+dx,y,side*1.203f),new(.047f,.047f,.043f),.009f);
                }
            motor.Geometry(service,"Tampas e juntas",motor.Paint,panels,true);
            motor.Geometry(service,"Fixadores",motor.Steel,bolts);
        }

        static void Base(IndustrialMotorBuilder motor)
        {
            var part = motor.Part("StructuralBase","mounting-base","Base estrutural","Base modular","Estrutura",
                "Pés de assentamento e travessas em quatro regiões da estrutura modular.",
                "Sustenta o conjunto e oferece pontos de fixação e alinhamento na fundação.",
                "Transfere os esforços do motor à estrutura de instalação.",default,new(0,.06f,-3.25f),true);
            var feet = new MotorMeshBuilder();
            foreach (int side in new[] {-1,1})
            {
                feet.Box(new(0,-.966f,side*.927f),new(2.41f,.12f,.36f),.032f);
                foreach (float x in new[] {-1.055f,1.055f})
                {
                    feet.MountPad(new(x,-1.084f,side*.845f),.13f,.263f,.079f);
                    feet.Box(new(x,-.923f,side*.942f),new(.43f,.266f,.23f),.034f);
                    feet.Box(new(x,-.842f,side*.866f),new(.17f,.48f,.15f),.024f,Quaternion.Euler(side*27,0,-x*16));
                }
            }
            motor.Geometry(part,"Pés e reforços",motor.Paint,feet,true);
        }

        static void Shield(IndustrialMotorBuilder motor, bool front)
        {
            var part = motor.Part(front ? "FrontEndShield" : "RearEndShield",front ? "front-shield" : "rear-shield","Tampas",
                front ? "Tampa do lado acionado" : "Tampa do lado da ventilação","Estrutura e apoio",
                front ? "Tampa nervurada W60 com tampa do mancal, registro circular e fixação à estrutura modular."
                    : "Tampa de fechamento do lado não acionado, junto ao ventilador externo.",
                "Fecha o motor e posiciona o mancal em relação à carcaça.",
                "A estrutura nervurada sustenta o rolamento e mantém o entreferro concêntrico.",
                new(front ? -1.461f : 1.421f,0,0),front ? new(-3.22f,.50f,1.68f) : new(2.28f,.32f,-1.83f),true);
            if (!front) part.localRotation = Quaternion.Euler(0,180,0);
            var disc = new MotorMeshBuilder();
            disc.Lathe(default,72,new(-.213f,.378f),new(-.213f,.468f),new(-.141f,.528f),new(-.096f,.915f),
                new(-.061f,1.023f),new(.044f,1.023f),new(.092f,.972f),new(.084f,.412f),new(.027f,.378f),new(-.213f,.378f));
            for (int y = -1; y <= 1; y += 2) for (int z = -1; z <= 1; z += 2)
                disc.Box(new(.013f,y*.691f,z*.699f),new(.155f,.42f,.42f),.061f,Quaternion.Euler(35*y*z,0,0));
            motor.Geometry(part,"Tampa nervurada",motor.Paint,disc,true);
            var ribs = new MotorMeshBuilder();
            RadialRibs(ribs,15,-.11f,.713f,new(.128f,.436f,.081f),.025f,-12);
            motor.Geometry(part,"Nervuras e apoios",motor.Paint,ribs);
            var fasteners = new MotorMeshBuilder();
            fasteners.Ring(-.238f,.105f,.211f,.365f,.024f,48);
            fasteners.Ring(-.301f,.050f,.193f,.266f,.011f,40);
            for (int i = 0; i < 8; i++) fasteners.Pin(-.111f,.071f,.048f,.012f,6,Polar(0,.951f,Tau*i/8));
            motor.Geometry(part,"Vedação e parafusos",motor.Steel,fasteners,true);
        }

        static void Ventilation(IndustrialMotorBuilder motor)
        {
            var inside = motor.Part("InternalVentilation","internal-fan","Ventilação","Ventilador interno","Refrigeração IC611",
                "Ventilador interno no lado acionado, apresentado no conjunto W60 IC611 da WEG.",
                "Move o ar dentro do motor fechado entre o estator, o rotor e o trocador.",
                "Transfere o calor das partes internas para o módulo superior por recirculação.",
                new(-1.264f,0,0),new(-3.16f,1.95f,-1.12f),rotates:true);
            motor.Fan(inside,.597f,.248f,10,motor.Edge,true);
            var outside = motor.Part("ExternalVentilation","external-fan","Ventilação","Ventilador externo","Refrigeração IC611",
                "Ventilador externo autoacionado, atrás da tampa traseira na representação horizontal IC611.",
                "Aspira ar ambiente e o impulsiona no sentido longitudinal pelo feixe tubular.",
                "O circuito externo remove calor do trocador mantendo o ar interno recirculando no motor.",
                new(1.831f,0,0),new(3.21f,.93f,.48f),rotates:true);
            motor.Fan(outside,.815f,.182f,11,motor.Steel,true);

            var ducts = motor.Part("AirDucts","air-ducts","Ventilação","Dutos de ar interno","Refrigeração IC611",
                "Bocais internos dianteiro e traseiro comunicam a carcaça com o espaço ao redor dos tubos. A cor destaca as passagens didáticas.",
                "Canalizam o ar aquecido das partes ativas até o trocador e devolvem o ar resfriado ao interior.",
                "As paredes dos tubos permitem transferência de calor com os dois fluxos fisicamente separados.",
                default,new(.69f,1.31f,-2.44f));
            var flow = new MotorMeshBuilder();
            foreach (int side in new[] {-1,1})
            {
                Frame(flow,new(side*.991f,1.092f,0),new(.595f,.39f,1.60f),.094f,.027f);
                flow.Box(new(side*1.143f,.654f,0),new(.116f,.68f,1.54f),.028f,Quaternion.Euler(0,0,side*18));
                foreach (float z in new[] {-.75f,.75f})
                    flow.Box(new(side*.981f,.766f,z),new(.45f,.47f,.096f),.026f,Quaternion.Euler(0,0,side*17));
            }
            motor.Geometry(ducts,"Dutos e defletores",motor.Brass,flow,true);
        }

        static void HeatExchanger(IndustrialMotorBuilder motor)
        {
            var group = Child(motor.Root,"HeatExchanger",Vector3.up*ExchangerCenter);
            var housing = motor.Part("ExchangerHousing",ExchangerId,"Trocador de calor","Trocador de calor ar-ar","Refrigeração IC611",
                "Módulo superior com carenagem, feixe tubular e abafador de saída. O isolamento mostra o conjunto térmico.",
                "Transfere calor do ar interno, que circula por fora dos tubos, ao ar ambiente, que atravessa o feixe.",
                "Os circuitos permanecem separados. A representação do percurso é didática.",default,ExchangerLift,true,parent:group);
            housing.GetComponent<MotorPart>().ConfigureIsolation(null,true);
            var shell = new MotorMeshBuilder();
            foreach (int side in new[] {-1,1})
            {
                shell.Box(new(0,0,side*1.04f),new(2.89f,1.60f,.114f),.052f);
                for (int n = 0; n < 3; n++)
                    shell.Box(new(-.037f,-.56f+n*.30f,side*1.106f),new(2.74f,.082f,.125f),.032f);
            }
            shell.Box(new(0,.798f,0),new(2.91f,.12f,2.22f),.045f);
            Frame(shell,new(0,-.79f,0),new(2.94f,.11f,2.21f),.13f,.034f);
            motor.Geometry(housing,"Cobertura e reforços",motor.Paint,shell,true);
            var trim = new MotorMeshBuilder();
            for (int side = -1; side <= 1; side += 2)
                foreach (float x in new[] {-1.35f,-.75f,0,.75f,1.35f})
                   trim.Box(new(x,-.765f,side*1.115f),new(.049f,.052f,.047f),.009f);
            motor.Geometry(housing,"Fixadores da cobertura",motor.Steel,trim);
            motor.Plate(housing,new(-.95f,.423f,-1.104f),"W60");

            var tubes = motor.Part("CoolingTubes","cooling-tubes","Trocador de calor","Tubos de troca térmica","Refrigeração IC611",
                "Feixe longitudinal de tubos ocos com diâmetro, disposição e quantidade didáticos.",
                "Conduz o fluxo externo dentro dos tubos e amplia a área de contato indireto com o ar recirculado.",
                "O calor atravessa a parede dos tubos entre os dois fluxos de ar.",
                default,new(0,4.55f,.24f),parent:group);
            tubes.GetComponent<MotorPart>().ConfigureIsolation(ExchangerId);
            var tubeBank = new MotorMeshBuilder();
            for (int row = 0; row < 5; row++) for (int column = 0; column < 10; column++)
            {
                var position = new Vector3(0,-.56f+row*.271f,-.817f+column*.177f+(row%2)*.071f);
                tubeBank.Ring(0,2.72f,.051f,.069f,.005f,12,position);
            }
            motor.Geometry(tubes,"Feixe de tubos ocos",motor.Steel,tubeBank,true);
            var ends = new MotorMeshBuilder();
            foreach (float x in new[] {-1.325f,1.325f})
            {
                foreach (float z in new[] {-.953f,.953f}) ends.Box(new(x,0,z),new(.09f,1.46f,.112f),.027f);
                foreach (float y in new[] {-.72f,.72f}) ends.Box(new(x,y,0),new(.09f,.11f,2.01f),.025f);
            }
            motor.Geometry(tubes,"Molduras do feixe",motor.Edge,ends,true);

            var outlet = motor.Part("AirOutlet","air-outlet","Trocador de calor","Saída de ar externo","Refrigeração IC611",
                "Abafador dianteiro do circuito externo, com perfis em zigue-zague inspirados na vista frontal IC611.",
                "Devolve ao ambiente o ar que atravessou os tubos.","As passagens abertas permitem descarregar o ar aquecido.",
                new(-1.545f,0,0),new(-1.66f,2.95f,0),true,parent:group);
            outlet.GetComponent<MotorPart>().ConfigureIsolation(ExchangerId);
            var bezel = new MotorMeshBuilder();
            foreach (float y in new[] {-.77f,.77f}) bezel.Box(new(0,y,0),new(.32f,.12f,2.14f),.028f);
            foreach (float z in new[] {-1.025f,1.025f}) bezel.Box(new(0,0,z),new(.32f,1.50f,.11f),.03f);
            motor.Geometry(outlet,"Moldura da saída",motor.Paint,bezel,true);
            var louvres = new MotorMeshBuilder();
            for (int i = 0; i < 6; i++)
            {
                float z = -.805f+i*.322f;
                var angle = Quaternion.Euler(i%2 == 0 ? 13 : -13,0,0);
                louvres.Box(new(.067f,0,z),new(.154f,1.32f,.112f),.019f,angle);
                for (int slot = 0; slot < 14; slot++)
                    louvres.Box(new Vector3(-.025f,0,z)+angle*Vector3.up*(-.604f+slot*.093f),new(.084f,.037f,.144f),.009f,angle);
            }
            motor.Geometry(outlet,"Perfis do abafador",motor.Edge,louvres,true);

            var inlet = motor.Part("AirInlet","air-inlet","Trocador de calor","Entrada de ar externo","Refrigeração IC611",
                "Carenagem posterior com entrada circular, proteção e transição para os tubos superiores.",
                "Guia o ar aspirado pelo ventilador externo até a região de entrada do feixe.",
                "O duto separa o arranjo de ventilação externa da carcaça fechada do motor.",new(1.63f,0,0),new(2.48f,2.63f,-.34f),true);
            inlet.GetComponent<MotorPart>().ConfigureIsolation(ExchangerId);
            var plenum = new MotorMeshBuilder();
            plenum.Lathe(new(.28f,0,0),64,new(-.30f,.861f),new(-.29f,.916f),new(-.15f,.978f),new(.22f,.978f),
                new(.351f,.897f),new(.359f,.828f),new(.27f,.825f),new(.17f,.90f),new(-.20f,.887f),new(-.30f,.861f));
            foreach (int side in new[] {-1,1})
            {
                plenum.Box(new(.30f,.984f,side*.945f),new(.61f,1.915f,.135f),.055f);
                plenum.Box(new(.094f,2.167f,side*.954f),new(.72f,1.01f,.131f),.048f,Quaternion.Euler(0,0,24));
            }
            plenum.Box(new(.448f,1.284f,0),new(.112f,1.02f,1.81f),.047f);
            plenum.Box(new(.269f,2.010f,0),new(.107f,1.38f,1.86f),.049f,Quaternion.Euler(0,0,25));
            plenum.Box(new(.02f,2.68f,0),new(.46f,.087f,1.98f),.032f,Quaternion.Euler(0,0,-24));
            motor.Geometry(inlet,"Transição do ventilador",motor.Paint,plenum,true);
            var guard = new MotorMeshBuilder();
            for (int i = 1; i < 10; i++)
            {
                float r = .09f*i;
                guard.Ring(.634f,.039f,r-.014f,r+.014f,.005f,36);
            }
            RadialRibs(guard,8,.625f,.434f,new(.046f,.823f,.041f),.012f);
            motor.Geometry(inlet,"Entrada protegida",motor.Edge,guard,true);
        }
    }
}
