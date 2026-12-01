using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static WegInside.EditorTools.IndustrialMotorBuilder;

namespace WegInside.EditorTools
{
    public static class MotorCatalogGenerator
    {
        public const string CatalogPath = CatalogFolder + "/MotorCatalog.asset";
        const string W50Brochure = "https://static.weg.net/medias/downloadcenter/h76/h21/WEG-w50-motor-eletrico-trifasico-50044136-brochure-portuguese-web.pdf";
        const string W50Technical = "https://static.weg.net/medias/downloadcenter/h55/hd2/WEG-w50-motor-eletrico-trifasico-50043899-brochure-portuguese-web.pdf";
        const string W60Brochure = "https://static.weg.net/medias/downloadcenter/haf/hd7/WEG-motores-de-inducao-trifasicos-linha-w60-50038673-catalogo-portugues-br-dc.pdf";
        const string W60Technical = "https://static.weg.net/medias/downloadcenter/h07/he0/WEG-w60-three-phase-induction-motor-50084225-brochure-english-web.pdf";
        const string W60Manual = "https://static.weg.net/medias/downloadcenter/h5b/h53/WEG-three-phase-induction-motors-w60-line-squirrel-cage-rotor-horizontal-12868866-manual-english-dc.pdf";

        [MenuItem("WEG Inside/Gerar modelos e catálogo 2.0")]
        public static void Generate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Encerre o Play Mode antes de gerar o catálogo.");
            Scene scene = SceneManager.GetSceneByPath(SceneSetupGenerator.ScenePath);
            if (!scene.IsValid() || !scene.isLoaded)
                throw new InvalidOperationException("Abra MotorExperience antes de gerar o catálogo.");
            var controller = scene.GetRootGameObjects().Select(root => root.GetComponent<MotorController>()).Single(motor => motor);
            var priorCatalog = AssetDatabase.LoadAssetAtPath<MotorCatalog>(CatalogPath);
            var binding = controller.GetComponent<MotorCatalogController>();
            if (scene.isDirty && (!priorCatalog || !binding || binding.Catalog != priorCatalog))
                throw new InvalidOperationException("Salve MotorExperience antes de vincular o catálogo.");
            var w22 = AssetDatabase.LoadAssetAtPath<GameObject>(MotorModelGenerator.PrefabPath);
            if (!w22) throw new InvalidOperationException("O catálogo requer o prefab Motor_W22 existente.");

            Folder(CatalogFolder);
            var definitions = new[]
            {
                Definition("w22","W22","Indução trifásica",w22,
                    "Explore como um motor de indução trifásico transforma energia elétrica em movimento.",
                    "Motor de indução trifásico com carcaça aletada, rotor de gaiola e ventilação externa.",
                    "Modelo didático inspirado na linha W22.",1.343f,36,23,.40f,2.20f,1.35f,22,220,.18f,
                    new[] { "stator" },"https://static.weg.net/medias/downloadcenter/hf8/h29/WEG-w22-three-phase-electric-motor-50029265-brochure-english-web.pdf"),
                Definition("w50","W50","Indução trifásica · IC411",W50ModelGenerator.Generate(),
                    "Motor trifásico industrial para condições severas. Na montagem horizontal B3D, as nervuras e a base de ferro fundido favorecem a rigidez. O ventilador externo conduz o ar pelas aletas e pelos defletores dianteiros.",
                    "B3D horizontal, IC411, carcaça FC-200, pintura inspirada em RAL 5009, rolamentos de esferas e sensores Pt100.",
                    "Modelo didático. A circulação interna ocorre pelo rotor e pelos dutos da carcaça. A velocidade é ilustrativa.",
                    1.56f,145,23,.37f,2.24f,1.56f,-22,207,.16f,new[] { "stator","windings" },W50Brochure,W50Technical),
                Definition("w60_ic611","W60 IC611","Indução trifásica · IC611",W60ModelGenerator.Generate(),
                    "Motor de indução modular para compressores, bombas, ventiladores e moinhos. No IC611, o trocador superior transfere calor entre o ar interno recirculado e o ar externo que atravessa os tubos.",
                    "Configuração horizontal IC611 com trocador ar-ar autoacionado, referência dimensional 355G com rolamentos e sensores Pt100.",
                    "Modelo didático. Os dois fluxos permanecem separados. A animação mostra a rotação ilustrativa do conjunto.",
                    1.149f,35,23,.35f,2.32f,1.78f,22,190,.14f,new[] { "stator","windings" },W60Brochure,W60Technical,W60Manual,
                    "https://www.weg.net/institutional/AR/pt/news/produtos-e-solucoes/w60-motor-line-launched-with-extended-power-ratings")
            };
            var additional = priorCatalog ? priorCatalog.Motors.Where(motor => motor && definitions.All(defined => defined.Id != motor.Id))
                : Enumerable.Empty<MotorDefinition>();
            var catalog = ScriptableObject.CreateInstance<MotorCatalog>();
            var serialized = new SerializedObject(catalog);
            var entries = serialized.FindProperty("motors");
            var motors = definitions.Concat(additional).ToArray();
            entries.arraySize = motors.Length;
            for (int i = 0; i < motors.Length; i++) entries.GetArrayElementAtIndex(i).objectReferenceValue = motors[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
            catalog = Persist(catalog,CatalogPath);
            AssetDatabase.SaveAssets();
            if (AttachCatalog(controller,catalog))
            {
                EditorSceneManager.MarkSceneDirty(scene);
                if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Falha ao salvar MotorExperience.");
            }
        }

        internal static bool AttachCatalog(MotorController controller, MotorCatalog catalog)
        {
            var binding = controller.GetComponent<MotorCatalogController>();
            if (!binding) binding = Undo.AddComponent<MotorCatalogController>(controller.gameObject);
            var serialized = new SerializedObject(binding);
            serialized.FindProperty("catalog").objectReferenceValue = catalog;
            return serialized.ApplyModifiedProperties();
        }

        static MotorDefinition Definition(string id, string line, string category, GameObject prefab,
            string description, string technical, string note, float height, float yaw, float pitch,
            float minZoom, float maxZoom, float duration, float explodedYaw, float rate, float opacity,
            string[] occluders, params string[] references)
        {
            var definition = ScriptableObject.CreateInstance<MotorDefinition>();
            definition.name = line;
            var data = new SerializedObject(definition);
            data.FindProperty("id").stringValue = id;
            data.FindProperty("displayName").stringValue = "WEG " + line;
            data.FindProperty("productLine").stringValue = line;
            data.FindProperty("category").stringValue = category;
            data.FindProperty("description").stringValue = description;
            data.FindProperty("technicalFeatures").stringValue = technical;
            data.FindProperty("educationalNote").stringValue = note;
            data.FindProperty("prefab").objectReferenceValue = prefab;
            data.FindProperty("placement").vector3Value = new Vector3(0,height,0);
            data.FindProperty("homeAngles").vector2Value = new Vector2(yaw,pitch);
            data.FindProperty("zoomLimits").vector2Value = new Vector2(minZoom,maxZoom);
            data.FindProperty("explosionTime").floatValue = duration;
            data.FindProperty("explodedYaw").floatValue = explodedYaw;
            data.FindProperty("rotationRate").floatValue = rate;
            data.FindProperty("xRayOpacity").floatValue = opacity;
            SetArray(data.FindProperty("rotorOccluders"),occluders);
            SetArray(data.FindProperty("references"),references);
            data.ApplyModifiedPropertiesWithoutUndo();
            return Persist(definition,$"{CatalogFolder}/{id}.asset");
        }

        static void SetArray(SerializedProperty property, string[] values)
        {
            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) property.GetArrayElementAtIndex(i).stringValue = values[i];
        }
    }
}
