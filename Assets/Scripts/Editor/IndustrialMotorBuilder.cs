using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;
using static WegInside.EditorTools.MotorMeshBuilder;

namespace WegInside.EditorTools
{
    sealed class IndustrialMotorBuilder
    {
        internal const float Tau = 2 * Mathf.PI;
        internal const string CatalogFolder = "Assets/Data/MotorCatalog";
        const string GeneratedLabel = "WEGInsideCatalogGenerated";
        readonly string meshFolder, dataFolder;
        public readonly Material Paint, Edge, Steel, Laminate, Copper, Dark, Brass, Mark;
        public Transform Root { get; }

        public IndustrialMotorBuilder(string model, string blue, string darkBlue)
        {
            meshFolder = Folder("Assets/Meshes/"+model);
            dataFolder = Folder(CatalogFolder+"/"+model);
            string materialFolder = Folder("Assets/Materials/"+model);
            Material Finish(string name, string hex, float metallic, float smoothness)
            {
                var mat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name };
                mat.SetColor("_BaseColor",MotorModelGenerator.ColorFrom(hex));
                mat.SetFloat("_Metallic",metallic);
                mat.SetFloat("_Smoothness",smoothness);
                mat.EnableKeyword("_EMISSION");
                return Persist(mat,$"{materialFolder}/{name}.mat");
            }
            Paint = Finish("Pintura",blue,.35f,.42f);
            Edge = Finish("Junções",darkBlue,.38f,.37f);
            Steel = Finish("Aço usinado","#AEB9C3",.74f,.55f);
            Laminate = Finish("Aço laminado","#454D57",.58f,.43f);
            Copper = Finish("Cobre","#BF723A",.62f,.44f);
            Dark = Finish("Isoladores e juntas","#253038",.26f,.32f);
            Brass = Finish("Latão","#D2A557",.69f,.46f);
            Mark = Finish("Gravação","#E0E7EA",.1f,.34f);
            Root = new GameObject("Motor_"+model).transform;
        }

        public GameObject Save()
        {
            string path = $"Assets/Prefabs/{Root.name}.prefab";
            CheckOwnership<GameObject>(path);
            var prefab = PrefabUtility.SaveAsPrefabAsset(Root.gameObject,path);
            if (!prefab) throw new InvalidOperationException("Falha ao salvar " + path);
            MarkGenerated(prefab);
            return prefab;
        }

        internal static string Folder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return path;
            int slash = path.LastIndexOf('/');
            AssetDatabase.CreateFolder(Folder(path[..slash]),path[(slash+1)..]);
            return path;
        }

        static T CheckOwnership<T>(string path) where T : Object
        {
            var existing = AssetDatabase.LoadMainAssetAtPath(path);
            if (!existing) return null;
            if (existing is T typed && AssetDatabase.GetLabels(existing).Contains(GeneratedLabel)) return typed;
            throw new InvalidOperationException("O gerador encontrou um asset de outro projeto ou tipo em " + path);
        }

        static void MarkGenerated(Object asset)
        {
            var labels = AssetDatabase.GetLabels(asset);
            if (!labels.Contains(GeneratedLabel)) AssetDatabase.SetLabels(asset,labels.Append(GeneratedLabel).ToArray());
        }

        internal static T Persist<T>(T fresh, string path) where T : Object
        {
            fresh.name = Path.GetFileNameWithoutExtension(path);
            try
            {
                T existing = CheckOwnership<T>(path);
                if (!existing)
                {
                    AssetDatabase.CreateAsset(fresh,path);
                    MarkGenerated(fresh);
                    return fresh;
                }
                EditorUtility.CopySerialized(fresh,existing);
                EditorUtility.SetDirty(existing);
                return existing;
            }
            finally
            {
                if (fresh && !EditorUtility.IsPersistent(fresh)) Object.DestroyImmediate(fresh);
            }
        }

        public Transform Part(string name, string id, string group, string title, string category,
            string description, string function, string importance, Vector3 position, Vector3 offset,
            bool exterior = false, bool rotates = false, Transform parent = null)
        {
            var data = ScriptableObject.CreateInstance<MotorPartData>();
            data.Configure(id,group,title,category,description,function,importance);
            var part = Child(parent ? parent : Root,name,position);
            part.gameObject.AddComponent<MotorPart>().Configure(Persist(data,$"{dataFolder}/{id}.asset"),offset,exterior,rotates);
            return part;
        }

        public static Transform Child(Transform parent, string name, Vector3 position = default)
        {
            var child = new GameObject(name).transform;
            child.SetParent(parent,false);
            child.localPosition = position;
            return child;
        }

        public Transform Geometry(Transform part, string name, Material finish, MotorMeshBuilder builder, bool hit = false)
        {
            var node = Child(part,name);
            string file = part.name+"_"+name;
            var mesh = Persist(builder.Build(file),$"{meshFolder}/{file}.asset");
            node.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            node.gameObject.AddComponent<MeshRenderer>().sharedMaterial = finish;
            if (hit)
            {
                mesh.SetPreBakeCollisionMesh(false,true);
                EditorUtility.SetDirty(mesh);
                node.gameObject.AddComponent<MeshCollider>().sharedMesh = mesh;
            }
            return node;
        }

        public static void HitBox(Transform part, Vector3 center, Vector3 size)
        {
            var hit = part.gameObject.AddComponent<BoxCollider>();
            hit.center = center;
            hit.size = size;
        }

        public static void RadialRibs(MotorMeshBuilder mesh, int count, float x, float radius,
            Vector3 size, float bevel, float lean = 0)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = i * Tau / count;
                var rotation = Quaternion.AngleAxis(angle*Mathf.Rad2Deg,Vector3.right);
                mesh.Box(Polar(x,radius,angle),size,bevel,rotation*Quaternion.Euler(0,0,lean));
            }
        }

        public static void Frame(MotorMeshBuilder mesh, Vector3 center, Vector3 size, float wall, float bevel)
        {
            foreach (int side in new[] {-1,1})
            {
                mesh.Box(center+Vector3.right*(side*(size.x-wall)*.5f),new(wall,size.y,size.z),bevel);
                mesh.Box(center+Vector3.forward*(side*(size.z-wall)*.5f),new(size.x-wall*2,size.y,wall),bevel);
            }
        }

        public void Bearing(Transform parent, bool front, float x, float bore, float outer, Vector3 offset, string family)
        {
            string end = front ? "dianteiro" : "traseiro";
            var part = Part(front ? "FrontBearing" : "RearBearing",front ? "front-bearing" : "rear-bearing","Rolamentos",
                "Rolamento "+end,"Apoio do eixo",$"Rolamento de esferas do lado {end} na montagem {family}.",
                "Sustenta o eixo e permite a rotação com baixo atrito.",
                front ? "Mantém o alinhamento no lado de acoplamento." : "Estabiliza a ponta que sustenta a ventilação.",
                new(x,0,0),offset,parent:parent);
            var races = new MotorMeshBuilder();
            float track = (bore+outer)*.5f;
            races.Ring(0,.19f,bore,track-.049f,.012f,40);
            races.Ring(0,.19f,track+.047f,outer,.012f,40);
            Geometry(part,"Pistas",Steel,races,true);
            var balls = new MotorMeshBuilder();
            for (int i = 0; i < 12; i++) balls.Sphere(Polar(0,track,Tau*i/12),.056f);
            Geometry(part,"Esferas",Steel,balls);
            var seals = new MotorMeshBuilder();
            seals.Ring(.09f,.035f,outer-.04f,outer+.025f,.007f,40);
            Geometry(part,"Anel de apoio",Dark,seals);
        }

        public void Fan(Transform part, float radius, float bore, int blades, Material material, bool centrifugal)
        {
            var hub = new MotorMeshBuilder();
            float hubRadius = Mathf.Max(radius*.34f,bore+.072f);
            hub.Ring(0,.21f,bore,hubRadius,.012f,36);
            if (centrifugal) hub.Ring(-.096f,.042f,hubRadius-.012f,radius*.92f,.007f,40);
            Geometry(part,"Cubo",Steel,hub,true);
            var fins = new MotorMeshBuilder();
            RadialRibs(fins,blades,0,radius*.62f,new(.16f,radius*.72f,.085f),.019f,centrifugal ? 12 : 26);
            Geometry(part,"Pás",material,fins,true);
        }

        public void Stator(float stack, float r, float bore, Vector3 offset, Vector3 coilOffset, string family)
        {
            var stator = Part("Stator","stator","Estator","Núcleo laminado","Sistema eletromagnético",
                $"Pacote didático de chapas ferromagnéticas do {family}, com ranhuras internas para as bobinas.",
                "Conduz o fluxo magnético produzido pelos enrolamentos.","A laminação limita correntes parasitas e perdas no aço.",default,offset);
            var core = new MotorMeshBuilder();
            core.Ring(0,stack,bore+.08f,r,.016f,56);
            RadialRibs(core,36,0,bore+.058f,new(stack-.025f,.10f,.055f),.012f);
            Geometry(stator,"Núcleo",Laminate,core,true);
            var laminations = new MotorMeshBuilder();
            for (int i = 0; i < 25; i++)
            {
                float x = Mathf.Lerp(-stack*.475f,stack*.475f,i/24f);
                laminations.Lathe(default,44,new(x-.008f,r),new(x,r+.009f),new(x+.008f,r));
            }
            Geometry(stator,"Lâminas",Steel,laminations);
            var coils = Part("Windings","windings","Estator","Enrolamentos de cobre","Sistema eletromagnético",
                $"Bobinas trifásicas e cabeças de bobina do {family} em representação didática.",
                "Criam o campo magnético girante que induz corrente na gaiola do rotor.",
                "A isolação elétrica e a ventilação das cabeças preservam a vida útil do enrolamento.",default,coilOffset);
            var copper = new MotorMeshBuilder();
            var ties = new MotorMeshBuilder();
            for (int i = 0; i < 18; i++)
            {
                float a = Tau * (i+.22f) / 18;
                for (int turn = 0; turn < 3; turn++)
                {
                    float p = a + .021f*turn;
                    float radius = bore+.073f+turn*.027f;
                    var path = new List<Vector3>();
                    for (int j = 0; j <= 9; j++)
                    {
                        float t = j / 9f;
                        path.Add(Polar(-stack*.49f-(.165f+.028f*turn)*Mathf.Sin(Mathf.PI*t),radius,p+.14f*(1-t)));
                    }
                    for (int j = 0; j <= 9; j++)
                    {
                        float t = j / 9f;
                        path.Add(Polar(stack*.49f+(.165f+.028f*turn)*Mathf.Sin(Mathf.PI*t),radius,p+.14f*t));
                    }
                    copper.Tube(path,.014f,6,true);
                }
                foreach (int side in new[] {-1,1})
                    ties.Box(Polar(side*(stack*.5f+.158f),bore+.099f,a+.07f),new(.069f,.095f,.045f),.01f,
                        Quaternion.AngleAxis((a+.07f)*Mathf.Rad2Deg,Vector3.right));
            }
            Geometry(coils,"Bobinas",Copper,copper,true);
            Geometry(coils,"Amarrações",Dark,ties);
        }

        public void Rotor(float stack, float radius, float shaft, Vector3 offset, string family, bool ventilated = false)
        {
            var part = Part("Rotor","rotor","Rotor","Rotor de gaiola","Sistema eletromagnético",
                $"Conjunto girante com núcleo de aço e gaiola condutora do {family}. As barras estão realçadas para inspeção.",
                "Converte a interação entre correntes induzidas e campo magnético em torque.",
                "Entrega ao eixo a potência mecânica do motor.",default,offset,rotates:true);
            var core = new MotorMeshBuilder();
            core.Ring(0,stack,ventilated ? radius*.76f : shaft+.008f,radius-.023f,.015f,56);
            if (ventilated)
            {
                core.Ring(0,stack,shaft+.008f,shaft+.108f,.013f,40);
                float middle = (shaft+.108f+radius*.76f)*.5f;
                RadialRibs(core,8,0,middle,new(stack-.018f,radius*.76f-shaft-.08f,.085f),.013f);
            }
            Geometry(part,"Pacote de aço",Laminate,core,true);
            var cage = new MotorMeshBuilder();
            foreach (int side in new[] {-1,1}) cage.Ring(side*(stack*.5f+.035f),.09f,radius-.104f,radius+.006f,.014f,48);
            for (int i = 0; i < 28; i++)
            {
                float a = Tau*i/28;
                cage.Tube(new[] { Polar(-stack*.5f,radius-.018f,a),Polar(stack*.5f,radius-.018f,a+.109f) },.026f,7);
            }
            Geometry(part,"Barras e anéis",Steel,cage);
        }

        public void Shaft(float front, float rear, float frontSeat, float rearSeat, float radius, Vector3 offset, string family)
        {
            var part = Part("Shaft","shaft","Eixo","Eixo","Transmissão mecânica",
                $"Eixo escalonado do {family}, com assentos de apoio e ponta para acoplamento.",
                "Transmite o torque do rotor à carga acionada.","As regiões usinadas mantêm concêntricos rotor, rolamentos e acoplamento.",default,offset,rotates:true);
            var geometry = new MotorMeshBuilder();
            geometry.Lathe(default,56,new(front,0),new(front,radius-.025f),new(front+.042f,radius),
                new(frontSeat-.125f,radius),new(frontSeat-.092f,radius+.032f),new(frontSeat+.11f,radius+.032f),
                new(frontSeat+.145f,radius+.07f),new(rearSeat-.14f,radius+.07f),new(rearSeat-.108f,radius+.032f),
                new(rearSeat+.12f,radius+.032f),new(rearSeat+.146f,radius),new(rear-.025f,radius),new(rear,radius-.022f),new(rear,0));
            geometry.Box(new(front+.24f,radius+.004f,0),new(.31f,.05f,.085f),.012f);
            Geometry(part,"Aço escalonado",Steel,geometry,true);
        }

        public void Eyes(Transform housing, (Vector3 Center, Quaternion Rotation)[] locations, float radius)
        {
            var eyes = new MotorMeshBuilder();
            foreach (var (center,rotation) in locations)
            {
                var path = new List<Vector3>();
                for (int i = 0; i < 24; i++) path.Add(center+rotation*Polar(0,radius,Tau*i/24));
                eyes.Tube(path,.038f,8,true);
                eyes.Box(center-Vector3.up*(radius+.048f),new(.16f,.10f,.19f),.019f);
            }
            Geometry(housing,"Olhais",Edge,eyes,true);
        }

        public void Plate(Transform housing, Vector3 position, string designation, bool positiveSide = false)
        {
            Vector3 center = Vector3.zero;
            Quaternion rotation = positiveSide ? Quaternion.Euler(0,180,0) : Quaternion.identity;
            var baseMesh = new MotorMeshBuilder();
            baseMesh.Box(center,new(.50f,.186f,.031f),.012f);
            Geometry(housing,"Placa de identificação",Dark,baseMesh).SetLocalPositionAndRotation(position,rotation);
            var letters = new MotorMeshBuilder();
            var glyphs = new Dictionary<char,string>
            {
                ['W']="10001/10001/10101/10101/01010", ['5']="11111/10000/11110/00001/11110",
                ['6']="01110/10000/11110/10001/01110", ['0']="01110/10001/10001/10001/01110"
            };
            for (int letter = 0; letter < designation.Length; letter++)
            {
                var rows = glyphs[designation[letter]].Split('/');
                for (int row = 0; row < rows.Length; row++)
                    for (int col = 0; col < rows[row].Length; col++)
                        if (rows[row][col] == '1')
                            letters.Box(center+new Vector3(-.137f+letter*.095f+col*.015f,.063f-row*.015f,-.018f),
                                new(.014f,.014f,.006f),.001f);
            }
            foreach (float x in new[] {-.215f,.215f})
                letters.Box(center+new Vector3(x,.028f,-.02f),new(.018f,.018f,.008f),.003f);
            letters.Box(center+new Vector3(0,-.049f,-.017f),new(.34f,.007f,.006f),.001f);
            Geometry(housing,"Gravação",Mark,letters).SetLocalPositionAndRotation(position,rotation);
        }

        public void Terminal(Vector3 position, Quaternion orientation, Vector3 size, Vector3 offset, string family)
        {
            var assembly = Child(Root,"TerminalAssembly",position);
            assembly.localRotation = orientation;
            var box = Part("TerminalBox","terminal-box","Caixa de ligação","Caixa de ligação principal","Conexões elétricas",
                $"Invólucro de conexão do {family}. A posição e o acesso seguem a configuração de referência.",
                "Aloja a entrada dos cabos e o conjunto de terminais.","Protege as ligações elétricas no ambiente industrial.",
                default,Quaternion.Inverse(orientation)*offset,true,parent:assembly);
            var casing = new MotorMeshBuilder();
            Frame(casing,default,size,.105f,.033f);
            Frame(casing,new(0,size.y*.465f,0),new(size.x+.084f,.091f,size.z+.084f),.119f,.023f);
            casing.Box(new(0,-size.y*.45f,0),new(size.x-.12f,.12f,size.z-.12f),.032f);
            Geometry(box,"Fundição",Paint,casing,true);
            var glands = new MotorMeshBuilder();
            foreach (float x in new[] {-size.x*.245f,size.x*.245f})
            {
                var node = Child(box,x<0 ? "Entrada esquerda" : "Entrada direita",new(x,-.034f,-size.z*.46f));
                node.localRotation = Quaternion.Euler(0,90,0);
                var flange = new MotorMeshBuilder();
                flange.Ring(.07f,.18f,.089f,.164f,.021f,20);
                Geometry(node,"Flange",Edge,flange);
                glands.Box(new(x,-.03f,-size.z*.4f),new(.35f,.31f,.17f),.029f);
            }
            Geometry(box,"Suportes dos cabos",Paint,glands);
            var lid = Part("TerminalLid","terminal-lid","Caixa de ligação","Tampa da caixa","Conexões elétricas",
                $"Tampa removível com flange de vedação da caixa de ligação do {family}.",
                "Fecha o compartimento e permite acesso durante a manutenção.","A junta limita a entrada de poeira e umidade.",
                new(0,size.y*.55f,0),Quaternion.Inverse(orientation)*(offset+new Vector3(.28f,.72f,-.35f)),true,parent:assembly);
            var iron = new MotorMeshBuilder();
            iron.Box(default,new(size.x+.085f,.124f,size.z+.085f),.035f);
            iron.Box(new(0,.066f,0),new(size.x-.065f,.1f,size.z-.065f),.029f);
            Geometry(lid,"Tampa fundida",Paint,iron,true);
            var trim = new MotorMeshBuilder();
            for (int n = 0; n < 3; n++) trim.Box(new(0,.118f,-.19f+.19f*n),new(size.x*.64f,.027f,.035f),.008f);
            Geometry(lid,"Nervuras da tampa",Edge,trim);
            var bolts = new MotorMeshBuilder();
            foreach (int x in new[] {-1,1}) foreach (int z in new[] {-1,1})
                bolts.Box(new(x*(size.x*.5f-.04f),.081f,z*(size.z*.5f-.04f)),new(.08f,.058f,.08f),.016f);
            Geometry(lid,"Parafusos da tampa",Steel,bolts);
            var connections = Part("Terminals","terminals","Caixa de ligação","Terminais elétricos","Conexões elétricas",
                $"Três pontos de ligação das fases do motor {family}, com isoladores em representação didática.",
                "Fazem a conexão elétrica entre a alimentação e os enrolamentos do estator.","A separação física e a isolação mantêm as fases independentes.",
                new(0,-size.y*.17f,0),Quaternion.Inverse(orientation)*(offset+new Vector3(-.22f,.25f,.39f)),parent:assembly);
            var board = new MotorMeshBuilder();
            board.Box(default,new(size.x*.78f,.095f,size.z*.66f),.02f);
            Geometry(connections,"Isolador",Dark,board,true);
            var contacts = new MotorMeshBuilder();
            for (int n = -1; n <= 1; n++)
            {
                contacts.Box(new(n*size.x*.235f,.065f,0),new(.134f,.05f,.26f),.017f);
                contacts.Box(new(n*size.x*.235f,.114f,-.045f),new(.092f,.083f,.105f),.022f);
            }
            Geometry(connections,"Contatos",Brass,contacts);
        }

        public void Sensors(float stackEnd, float bearingEnd, float radius, Vector3 offset, string family)
        {
            var sensors = Part("TemperatureSensors","temperature-sensors","Instrumentação","Sensores de temperatura","Monitoramento",
                $"Termorresistências Pt100 representativas nos enrolamentos e mancais do {family}.",
                "Permitem acompanhar a temperatura para identificar aquecimento anormal.",
                "As leituras ajudam a proteger o isolamento das bobinas e os rolamentos.",default,offset);
            var probes = new MotorMeshBuilder();
            var wires = new MotorMeshBuilder();
            foreach (int side in new[] {-1,1})
            {
                probes.Pin(side*stackEnd,.15f,.036f,.01f,12,new(0,radius*.7f,-radius*.7f));
                probes.Pin(side*bearingEnd,.15f,.037f,.009f,12,new(0,.25f,-.21f));
                wires.Tube(new[] { new Vector3(side*stackEnd,radius*.7f,-radius*.7f),
                    new Vector3(side*(stackEnd-.15f),radius*.79f,-radius*.73f),
                    new Vector3(side*.16f,radius*.99f,-radius*.50f) },.016f,7);
                wires.Tube(new[] { new Vector3(side*bearingEnd,.25f,-.21f),
                    new Vector3(side*bearingEnd,.48f,-.28f), new Vector3(side*(bearingEnd-.1f),.62f,-.42f) },.013f,7);
            }
            Geometry(sensors,"Pt100",Brass,probes,true);
            Geometry(sensors,"Condutores",Copper,wires,true);
        }
    }
}
