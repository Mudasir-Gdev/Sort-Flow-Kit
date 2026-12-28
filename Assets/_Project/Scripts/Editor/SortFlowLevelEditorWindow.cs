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
            "Food Variants",
            "Food Colors",
            "Total Foods",
            "Belt Speed",
            "Crate Colors",
            "Target Time (seconds)"
        };

        private static readonly string[] FoodShapeLabels =
        {
            "Round Foods (Circle)",
            "Square Bites (Square)",
            "Wedges and Slices (Triangle)"
        };

        private ObjectField levelPicker;
        private VisualElement propertiesRoot;
        private ScrollView resultsRoot;
        private Label statusLabel;
        private Label validationSummaryLabel;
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

            validationSummaryLabel = new Label("Validation has not been run yet.");
            validationSummaryLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            validationSummaryLabel.style.whiteSpace = WhiteSpace.Normal;
            validationSummaryLabel.style.marginTop = 6f;
            rootVisualElement.Add(validationSummaryLabel);

            resultsRoot = new ScrollView();
            resultsRoot.style.flexGrow = 1f;
            resultsRoot.style.marginTop = 8f;
            rootVisualElement.Add(resultsRoot);

            Label limits = new Label(
                "Validation checks level data consistency. Random spawn fairness still needs Play Mode testing. Star and reward rules come from shared gameplay configuration.");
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

                if (EditableProperties[i] == "itemShapes")
                {
                    propertyContainer.Add(CreateFoodVariantField(property));
                    continue;
                }

                PropertyField field = new PropertyField(property, PropertyLabels[i]);
                field.BindProperty(property);
                propertyContainer.Add(field);

                if (EditableProperties[i] == "beltSpeed")
                {
                    propertyContainer.Add(CreateHint(
                        "Higher values move foods faster. Existing levels: early 0.65-1.20; later 1.24-1.54."));
                }
                else if (EditableProperties[i] == "targetTimeSeconds")
                {
                    propertyContainer.Add(CreateHint("Affects the time thresholds used for star awards."));
                }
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

        private VisualElement CreateFoodVariantField(SerializedProperty shapesProperty)
        {
            Foldout foldout = new Foldout
            {
                name = "food-variants",
                text = PropertyLabels[1],
                value = true
            };
            IntegerField sizeField = new IntegerField("Size")
            {
                value = shapesProperty.arraySize
            };
            VisualElement rows = new VisualElement { name = "food-variant-rows" };
            foldout.Add(sizeField);
            foldout.Add(rows);
            PopulateFoodVariantFields(rows, shapesProperty.arraySize);

            sizeField.RegisterValueChangedCallback(change =>
            {
                int newSize = Mathf.Max(0, change.newValue);
                if (newSize != change.newValue)
                {
                    sizeField.SetValueWithoutNotify(newSize);
                }

                SerializedProperty shapes = serializedLevel.FindProperty("itemShapes");
                if (shapes.arraySize == newSize)
                {
                    return;
                }

                shapes.arraySize = newSize;
                serializedLevel.ApplyModifiedProperties();
                EditorUtility.SetDirty(selectedLevel);
                SetStatus("Unsaved changes. Select Save Level to write them to the asset.");
                PopulateFoodVariantFields(rows, newSize);
            });

            return foldout;
        }

        private void PopulateFoodVariantFields(VisualElement rows, int shapeCount)
        {
            rows.Clear();
            SerializedProperty shapes = serializedLevel.FindProperty("itemShapes");
            for (int i = 0; i < shapeCount; i++)
            {
                int shapeIndex = i;
                int enumIndex = shapes.GetArrayElementAtIndex(i).enumValueIndex;
                string selectedLabel = enumIndex >= 0 && enumIndex < FoodShapeLabels.Length
                    ? FoodShapeLabels[enumIndex]
                    : "Unknown enum value (" + enumIndex + ")";
                List<string> choices = new List<string>(FoodShapeLabels);
                if (!choices.Contains(selectedLabel))
                {
                    choices.Add(selectedLabel);
                }

                PopupField<string> shapeField = new PopupField<string>(
                    "Food " + (i + 1),
                    choices,
                    selectedLabel);
                shapeField.RegisterValueChangedCallback(change =>
                {
                    int selectedIndex = Array.IndexOf(FoodShapeLabels, change.newValue);
                    if (selectedIndex < 0)
                    {
                        return;
                    }

                    SerializedProperty currentShapes = serializedLevel.FindProperty("itemShapes");
                    if (shapeIndex >= currentShapes.arraySize)
                    {
                        return;
                    }

                    currentShapes.GetArrayElementAtIndex(shapeIndex).enumValueIndex = selectedIndex;
                    serializedLevel.ApplyModifiedProperties();
                    EditorUtility.SetDirty(selectedLevel);
                    SetStatus("Unsaved changes. Select Save Level to write them to the asset.");
                });
                rows.Add(shapeField);
            }
        }

        private static Label CreateHint(string text)
        {
            Label hint = new Label(text);
            hint.style.whiteSpace = WhiteSpace.Normal;
            hint.style.fontSize = 11f;
            hint.style.marginLeft = 4f;
            hint.style.marginBottom = 4f;
            return hint;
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
            validationSummaryLabel.text =
                (result.Passed ? "PASS" : "FAIL") + " — " + result.PassedCount + " passed, " +
                result.FailedCount + " failed.";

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
                ? "Validation passed. See the summary and level details below."
                : "Validation found issues. Review the failed entries below and run validation again.");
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
