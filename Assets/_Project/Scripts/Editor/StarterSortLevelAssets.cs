#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace SortFlowKit.Editor
{
    public static class StarterSortLevelAssets
    {
        private const string RootPath = "Assets/_Project/Resources/SortLevels";
        private const string LevelsPath = RootPath + "/Levels";
        private const string CatalogPath = RootPath + "/SortLevelCatalog.asset";

        [MenuItem("Sort Flow Kit/Create Starter Level Assets")]
        public static void CreateStarterLevels()
        {
            EnsureFolder("Assets/_Project/Resources");
            EnsureFolder(RootPath);
            EnsureFolder(LevelsPath);

            SortShape[] circle = { SortShape.Circle };
            SortShape[] twoShapes = { SortShape.Circle, SortShape.Square };
            SortShape[] allShapes = { SortShape.Circle, SortShape.Square, SortShape.Triangle };
            SortColor[] coral = { SortColor.Coral };
            SortColor[] coralBlue = { SortColor.Coral, SortColor.Blue };
            SortColor[] allColors = { SortColor.Coral, SortColor.Blue, SortColor.Yellow };

            int[] counts = { 8, 8, 10, 12, 14, 16, 18, 20, 22, 24 };
            float[] speeds = { 0.65f, 0.72f, 0.78f, 0.84f, 0.9f, 0.96f, 1.02f, 1.08f, 1.14f, 1.2f };
            float[] targetTimes = { 18f, 20f, 23f, 27f, 31f, 35f, 39f, 43f, 47f, 51f };
            SortLevelDefinition[] definitions = new SortLevelDefinition[counts.Length];

            for (int i = 0; i < definitions.Length; i++)
            {
                int number = i + 1;
                string path = LevelsPath + "/Level" + number.ToString("00") + ".asset";
                SortLevelDefinition definition = AssetDatabase.LoadAssetAtPath<SortLevelDefinition>(path);
                if (definition == null)
                {
                    definition = ScriptableObject.CreateInstance<SortLevelDefinition>();
                    SortShape[] shapes = number == 1 ? circle : number == 2 ? twoShapes : allShapes;
                    SortColor[] colors = number == 1 ? coral : number <= 3 ? coralBlue : allColors;
                    definition.Configure(number, shapes, colors, counts[i], speeds[i], colors, targetTimes[i]);
                    AssetDatabase.CreateAsset(definition, path);
                }

                definitions[i] = definition;
            }

            SortLevelCatalog catalog = AssetDatabase.LoadAssetAtPath<SortLevelCatalog>(CatalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<SortLevelCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }

            catalog.Configure(definitions);
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            string error = catalog.ValidateCatalog();
            if (error != null)
            {
                throw new InvalidOperationException(error);
            }
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            int separator = path.LastIndexOf('/');
            string parent = path.Substring(0, separator);
            string folder = path.Substring(separator + 1);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folder);
        }
    }
}
#endif
