using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace SortFlowKit.Editor
{
    public sealed class SortFlowLevelEditorWindow : EditorWindow
    {
        private static readonly string[] EditableProperties =
        {
            "levelNumber",
            "itemShapes",
            "itemColors",
            "totalItemCount",
            "beltSpeed",
            "binColors",
            "targetTimeSeconds"
        };

        private static readonly string[] PropertyLabels =
        {
            "Level ID",
            "Item Shapes",
            "Item Colors",
            "Total Item Count",
            "Belt Speed",
            "Bin Colors",
            "Target Time (seconds)"
        };

        private ObjectField levelPicker;
        private VisualElement propertiesRoot;
        private ScrollView resultsRoot;
        private Label statusLabel;
        private SortLevelDefinition selectedLevel;
        private SerializedObject serializedLevel;

        [MenuItem("Sort Flow/Level Editor")]
        public static void OpenWindow()
        {
            SortFlowLevelEditorWindow window = GetWindow<SortFlowLevelEditorWindow>();
            window.titleContent = new GUIContent("Level Editor");
            window.minSize = new Vector2(460f, 520f);
            window.Show();
        }

        public void CreateGUI()
        {
            rootVisualElement.Clear();
            rootVisualElement.style.paddingLeft = 12f;
            rootVisualElement.style.paddingRight = 12f;
            rootVisualElement.style.paddingTop = 10f;
            rootVisualElement.style.paddingBottom = 10f;

            Label title = new Label("SORT FLOW / LEVEL EDITOR");
            title.style.unityFontStyleAndWeight = FontStyle.Bold;
            title.style.fontSize = 16f;
            rootVisualElement.Add(title);

            Label scope = new Label(
                "Edits the existing SortLevelDefinition assets used by the gameplay catalog.");
            scope.style.whiteSpace = WhiteSpace.Normal;
            scope.style.marginTop = 4f;
            scope.style.marginBottom = 8f;
            rootVisualElement.Add(scope);

            levelPicker = new ObjectField("Existing Level Asset")
            {
                name = "level-picker",
                objectType = typeof(SortLevelDefinition),
                allowSceneObjects = false
            };
            levelPicker.RegisterValueChangedCallback(change =>
                SelectLevel(change.newValue as SortLevelDefinition));
            rootVisualElement.Add(levelPicker);

            VisualElement actionRow = new VisualElement();
            actionRow.style.flexDirection = FlexDirection.Row;
            actionRow.style.marginTop = 6f;
            rootVisualElement.Add(actionRow);

            Button saveButton = new Button(SaveSelectedLevel)
            {
                name = "save-level",
                text = "Save Level"
            };
            actionRow.Add(saveButton);
            Button duplicateButton = new Button(() => DuplicateSelectedLevel())
            {
                name = "duplicate-level",
                text = "Duplicate Level"
            };
            duplicateButton.style.marginLeft = 6f;
            actionRow.Add(duplicateButton);

            propertiesRoot = new VisualElement();
            propertiesRoot.style.marginTop = 8f;
            rootVisualElement.Add(propertiesRoot);

            statusLabel = new Label("Select a level asset to edit.");
            statusLabel.style.whiteSpace = WhiteSpace.Normal;
            statusLabel.style.marginTop = 4f;
            rootVisualElement.Add(statusLabel);

            VisualElement validationRow = new VisualElement();
            validationRow.style.flexDirection = FlexDirection.Row;
            validationRow.style.marginTop = 8f;
            rootVisualElement.Add(validationRow);
            validationRow.Add(new Button(ValidateSelectedLevel) { name = "validate-level", text = "Validate Selected" });
            Button validateAllButton = new Button(ValidateAllLevels)
            {
                name = "validate-all",
                text = "Validate All Levels"
            };
            validateAllButton.style.marginLeft = 6f;
            validationRow.Add(validateAllButton);

            resultsRoot = new ScrollView();
            resultsRoot.style.flexGrow = 1f;
            resultsRoot.style.marginTop = 8f;
            rootVisualElement.Add(resultsRoot);

            Label limits = new Label(
                "Limits: checks data validity, not all random spawn outcomes. Star rules and rewards are the existing gameplay/config values; this asset has no per-level star-score or coin/token fields.");
            limits.style.whiteSpace = WhiteSpace.Normal;
            limits.style.marginTop = 8f;
            rootVisualElement.Add(limits);

            List<SortLevelDefinition> levels = SortLevelAssetValidator.FindAllLevels();
            if (levels.Count > 0)
            {
                SelectLevel(levels[0]);
            }
        }

        public void SelectLevel(SortLevelDefinition level)
        {
            selectedLevel = level;
            if (levelPicker != null && levelPicker.value != level)
            {
                levelPicker.SetValueWithoutNotify(level);
            }

            BuildPropertyFields();
            if (statusLabel != null)
            {
                statusLabel.text = level == null
                    ? "Select a level asset to edit."
                    : "Selected: " + AssetDatabase.GetAssetPath(level);
            }
        }

        public SortLevelDefinition DuplicateSelectedLevel()
        {
            if (selectedLevel == null)
            {
                SetStatus("Select a level asset before duplicating.");
                return null;
            }

            SaveSelectedLevel();
            SortLevelCatalog catalog = AssetDatabase.LoadAssetAtPath<SortLevelCatalog>(SortLevelAssetValidator.CatalogPath);
            if (catalog == null)
            {
                SetStatus("Cannot duplicate: SortLevelCatalog is missing.");
                return null;
            }

            List<SortLevelDefinition> levels = SortLevelAssetValidator.FindAllLevels();
            int highestLevelNumber = 0;
            for (int i = 0; i < levels.Count; i++)
            {
                highestLevelNumber = Mathf.Max(highestLevelNumber, levels[i].LevelNumber);
            }

            if (highestLevelNumber == int.MaxValue)
            {
                SetStatus("Cannot duplicate: no unused positive level ID is available.");
                return null;
            }

            int newLevelNumber = highestLevelNumber + 1;
            string desiredPath = SortLevelAssetValidator.LevelsFolder + "/Level" + newLevelNumber.ToString("00") + ".asset";
            string assetPath = AssetDatabase.GenerateUniqueAssetPath(desiredPath);
            SortLevelDefinition duplicate = CreateInstance<SortLevelDefinition>();
            duplicate.name = Path.GetFileNameWithoutExtension(assetPath);
            duplicate.Configure(
                newLevelNumber,
                CloneArray(selectedLevel.ItemShapes),
                CloneArray(selectedLevel.ItemColors),
                selectedLevel.TotalItemCount,
                selectedLevel.BeltSpeed,
                CloneArray(selectedLevel.BinColors),
                selectedLevel.TargetTimeSeconds);

            AssetDatabase.CreateAsset(duplicate, assetPath);
            EditorUtility.SetDirty(duplicate);

            List<SortLevelDefinition> catalogLevels = new List<SortLevelDefinition>();
            if (catalog.Levels != null)
            {
                catalogLevels.AddRange(catalog.Levels);
            }

            catalogLevels.Add(duplicate);
            catalog.Configure(catalogLevels.ToArray());
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);

            SelectLevel(duplicate);
            SetStatus("Duplicated and saved as " + assetPath + " (level " + newLevelNumber + ").");
            return duplicate;
        }

        private void BuildPropertyFields()
        {
            if (propertiesRoot == null)
            {
                return;
            }

            propertiesRoot.Clear();
            serializedLevel = null;
            if (selectedLevel == null)
            {
                propertiesRoot.Add(new HelpBox("Select a SortLevelDefinition asset to edit its existing fields.", HelpBoxMessageType.Info));
                return;
            }

            VisualElement propertyContainer = new VisualElement();
            propertiesRoot.Add(propertyContainer);

            serializedLevel = new SerializedObject(selectedLevel);
            serializedLevel.Update();
            for (int i = 0; i < EditableProperties.Length; i++)
            {
                SerializedProperty property = serializedLevel.FindProperty(EditableProperties[i]);
                if (property == null)
                {
                    continue;
                }

                PropertyField field = new PropertyField(property, PropertyLabels[i]);
                field.BindProperty(property);
                propertyContainer.Add(field);
            }

            propertyContainer.TrackSerializedObjectValue(serializedLevel, _ =>
            {
                if (selectedLevel != null)
                {
                    EditorUtility.SetDirty(selectedLevel);
                    SetStatus("Unsaved changes. Select Save Level to write them to the asset.");
                }
            });
        }

        private void SaveSelectedLevel()
        {
            if (selectedLevel == null || serializedLevel == null)
            {
                SetStatus("Select a level asset before saving.");
                return;
            }

            serializedLevel.ApplyModifiedProperties();
            EditorUtility.SetDirty(selectedLevel);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(
                AssetDatabase.GetAssetPath(selectedLevel),
                ImportAssetOptions.ForceUpdate);
            serializedLevel.Update();
            SetStatus("Saved " + AssetDatabase.GetAssetPath(selectedLevel) + ".");
        }

        private void ValidateSelectedLevel()
        {
            DisplayValidation(SortLevelAssetValidator.ValidateLevel(selectedLevel));
        }

        private void ValidateAllLevels()
        {
            DisplayValidation(SortLevelAssetValidator.ValidateAllLevels());
        }

        private void DisplayValidation(SortLevelValidationResult result)
        {
            resultsRoot.Clear();
            Label summary = new Label(
                (result.Passed ? "PASS" : "FAIL") + " — " + result.PassedCount + " passed, " +
                result.FailedCount + " failed.");
            summary.style.unityFontStyleAndWeight = FontStyle.Bold;
            resultsRoot.Add(summary);

            for (int i = 0; i < result.Entries.Count; i++)
            {
                SortLevelValidationEntry entry = result.Entries[i];
                Label line = new Label(
                    (entry.Passed ? "PASS  " : "FAIL  ") + entry.Name +
                    (string.IsNullOrEmpty(entry.AssetPath) ? string.Empty : "  —  " + entry.AssetPath));
                line.style.whiteSpace = WhiteSpace.Normal;
                line.style.marginTop = 4f;
                resultsRoot.Add(line);

                for (int issueIndex = 0; issueIndex < entry.Issues.Count; issueIndex++)
                {
                    Label issue = new Label("  • " + entry.Issues[issueIndex]);
                    issue.style.whiteSpace = WhiteSpace.Normal;
                    resultsRoot.Add(issue);
                }
            }

            SetStatus(result.Passed
                ? "Validation passed. " + SortLevelAssetValidator.RandomSpawnLimit + " " +
                  SortLevelAssetValidator.RewardNote + " " + SortLevelAssetValidator.LevelOrderNote
                : "Validation found issues. Fix the failed entries and run validation again.");
        }

        private void SetStatus(string message)
        {
            if (statusLabel != null)
            {
                statusLabel.text = message;
            }
        }

        private static T[] CloneArray<T>(T[] source)
        {
            return source == null ? Array.Empty<T>() : (T[])source.Clone();
        }
    }
}
