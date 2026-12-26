using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace SortFlowKit.Editor
{
    public sealed class SortFlowLevelGeneratorWindow : EditorWindow
    {
        private IntegerField seedField;
        private EnumField bandField;
        private IntegerField countField;
        private IntegerField minColorsField;
        private IntegerField maxColorsField;
        private IntegerField minShapesField;
        private IntegerField maxShapesField;
        private IntegerField minItemsField;
        private IntegerField maxItemsField;
        private FloatField minSpeedField;
        private FloatField maxSpeedField;
        private FloatField minSecPerItemField;
        private FloatField maxSecPerItemField;
        private Label statusLabel;
        private ScrollView resultsRoot;

        [MenuItem("Sort Flow/Level Generator")]
        public static void OpenWindow()
        {
            SortFlowLevelGeneratorWindow window = GetWindow<SortFlowLevelGeneratorWindow>();
            window.titleContent = new GUIContent("Level Generator");
            window.minSize = new Vector2(460f, 560f);
            window.Show();
        }

        public void CreateGUI()
        {
            rootVisualElement.Clear();
            rootVisualElement.style.paddingLeft = 12f;
            rootVisualElement.style.paddingRight = 12f;
            rootVisualElement.style.paddingTop = 10f;
            rootVisualElement.style.paddingBottom = 10f;

            Label title = new Label("SORT FLOW / LEVEL GENERATOR");
            title.style.unityFontStyleAndWeight = FontStyle.Bold;
            title.style.fontSize = 16f;
            rootVisualElement.Add(title);

            Label scope = new Label(
                "Seeded generator that creates SortLevelDefinition assets and validates each one with the Task 6A SortLevelAssetValidator before keeping it in SortLevelCatalog.");
            scope.style.whiteSpace = WhiteSpace.Normal;
            scope.style.marginTop = 4f;
            scope.style.marginBottom = 8f;
            rootVisualElement.Add(scope);

            seedField = new IntegerField("Seed") { value = 1001 };
            rootVisualElement.Add(seedField);

            bandField = new EnumField("Difficulty Band", SortDifficultyBand.Easy);
            bandField.RegisterValueChangedCallback(evt =>
                LoadProfileIntoFields(SortLevelGenerator.GetDefaultProfile((SortDifficultyBand)evt.newValue)));
            rootVisualElement.Add(bandField);

            countField = new IntegerField("Level Count") { value = 1 };
            countField.RegisterValueChangedCallback(evt =>
            {
                if (evt.newValue < 1)
                {
                    countField.SetValueWithoutNotify(1);
                }
            });
            rootVisualElement.Add(countField);

            Label bandHeader = new Label("Difficulty Band Tuning (editable)");
            bandHeader.style.unityFontStyleAndWeight = FontStyle.Bold;
            bandHeader.style.marginTop = 10f;
            rootVisualElement.Add(bandHeader);

            minColorsField = new IntegerField("Min Colors / Bins");
            maxColorsField = new IntegerField("Max Colors / Bins");
            minShapesField = new IntegerField("Min Shapes");
            maxShapesField = new IntegerField("Max Shapes");
            minItemsField = new IntegerField("Min Total Items");
            maxItemsField = new IntegerField("Max Total Items");
            minSpeedField = new FloatField("Min Belt Speed");
            maxSpeedField = new FloatField("Max Belt Speed");
            minSecPerItemField = new FloatField("Min Target Sec / Item");
            maxSecPerItemField = new FloatField("Max Target Sec / Item");

            rootVisualElement.Add(minColorsField);
            rootVisualElement.Add(maxColorsField);
            rootVisualElement.Add(minShapesField);
            rootVisualElement.Add(maxShapesField);
            rootVisualElement.Add(minItemsField);
            rootVisualElement.Add(maxItemsField);
            rootVisualElement.Add(minSpeedField);
            rootVisualElement.Add(maxSpeedField);
            rootVisualElement.Add(minSecPerItemField);
            rootVisualElement.Add(maxSecPerItemField);

            LoadProfileIntoFields(SortLevelGenerator.GetDefaultProfile(SortDifficultyBand.Easy));

            VisualElement actionRow = new VisualElement();
            actionRow.style.flexDirection = FlexDirection.Row;
            actionRow.style.marginTop = 10f;
            rootVisualElement.Add(actionRow);

            actionRow.Add(new Button(PreviewCandidate) { text = "Preview" });

            Button generateButton = new Button(GenerateLevels) { text = "Generate & Add to Catalog" };
            generateButton.style.marginLeft = 6f;
            actionRow.Add(generateButton);

            Button validateAllButton = new Button(ValidateAllLevels) { text = "Validate All Levels" };
            validateAllButton.style.marginLeft = 6f;
            actionRow.Add(validateAllButton);

            statusLabel = new Label("Ready.");
            statusLabel.style.whiteSpace = WhiteSpace.Normal;
            statusLabel.style.marginTop = 8f;
            rootVisualElement.Add(statusLabel);

            resultsRoot = new ScrollView();
            resultsRoot.style.flexGrow = 1f;
            resultsRoot.style.marginTop = 8f;
            rootVisualElement.Add(resultsRoot);

            Label limits = new Label("Honest limit: " + SortLevelGenerator.SolvabilityLimitNote);
            limits.style.whiteSpace = WhiteSpace.Normal;
            limits.style.marginTop = 8f;
            rootVisualElement.Add(limits);
        }

        private void LoadProfileIntoFields(SortDifficultyBandProfile profile)
        {
            minColorsField.SetValueWithoutNotify(profile.MinColors);
            maxColorsField.SetValueWithoutNotify(profile.MaxColors);
            minShapesField.SetValueWithoutNotify(profile.MinShapes);
            maxShapesField.SetValueWithoutNotify(profile.MaxShapes);
            minItemsField.SetValueWithoutNotify(profile.MinItems);
            maxItemsField.SetValueWithoutNotify(profile.MaxItems);
            minSpeedField.SetValueWithoutNotify(profile.MinBeltSpeed);
            maxSpeedField.SetValueWithoutNotify(profile.MaxBeltSpeed);
            minSecPerItemField.SetValueWithoutNotify(profile.MinSecondsPerItem);
            maxSecPerItemField.SetValueWithoutNotify(profile.MaxSecondsPerItem);
        }

        private SortDifficultyBandProfile ReadProfileFromFields()
        {
            SortDifficultyBand band = (SortDifficultyBand)bandField.value;
            return new SortDifficultyBandProfile
            {
                DisplayName = band.ToString(),
                MinColors = minColorsField.value,
                MaxColors = maxColorsField.value,
                MinShapes = minShapesField.value,
                MaxShapes = maxShapesField.value,
                MinItems = minItemsField.value,
                MaxItems = maxItemsField.value,
                MinBeltSpeed = minSpeedField.value,
                MaxBeltSpeed = maxSpeedField.value,
                MinSecondsPerItem = minSecPerItemField.value,
                MaxSecondsPerItem = maxSecPerItemField.value
            };
        }

        private void PreviewCandidate()
        {
            resultsRoot.Clear();
            SortDifficultyBand band = (SortDifficultyBand)bandField.value;
            int nextLevelNumber = SortLevelGenerator.GetNextLevelNumber();
            SortDifficultyBandProfile profile = ReadProfileFromFields();
            int count = Mathf.Max(1, countField.value);

            for (int i = 0; i < count; i++)
            {
                SortGeneratedLevelSpec spec = SortLevelGenerator.BuildSpec(
                    seedField.value + i,
                    band,
                    nextLevelNumber + i,
                    profile);
                Label line = new Label("PREVIEW  " + spec.Summary());
                line.style.whiteSpace = WhiteSpace.Normal;
                line.style.marginTop = 4f;
                resultsRoot.Add(line);
            }

            statusLabel.text = "Previewed " + count + " candidate level(s). Nothing was saved.";
        }

        private void GenerateLevels()
        {
            resultsRoot.Clear();
            SortDifficultyBand band = (SortDifficultyBand)bandField.value;
            int count = Mathf.Max(1, countField.value);
            SortDifficultyBandProfile profile = ReadProfileFromFields();

            SortGenerationReport report = SortLevelGenerator.GenerateAndSaveLevels(
                seedField.value,
                band,
                count,
                profile);

            for (int i = 0; i < report.Accepted.Count; i++)
            {
                Label line = new Label("ACCEPTED  " + report.Accepted[i].Summary() + " -> " + report.AcceptedPaths[i]);
                line.style.whiteSpace = WhiteSpace.Normal;
                line.style.marginTop = 4f;
                resultsRoot.Add(line);
            }

            for (int i = 0; i < report.Rejections.Count; i++)
            {
                Label line = new Label("REJECTED  " + report.Rejections[i]);
                line.style.whiteSpace = WhiteSpace.Normal;
                line.style.marginTop = 4f;
                resultsRoot.Add(line);
            }

            statusLabel.text = report.Accepted.Count + " accepted, " + report.Rejections.Count + " rejected.";
        }

        private void ValidateAllLevels()
        {
            resultsRoot.Clear();
            SortLevelValidationResult result = SortLevelAssetValidator.ValidateAllLevels();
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

                for (int j = 0; j < entry.Issues.Count; j++)
                {
                    Label issue = new Label("  • " + entry.Issues[j]);
                    issue.style.whiteSpace = WhiteSpace.Normal;
                    resultsRoot.Add(issue);
                }
            }

            statusLabel.text = result.Passed
                ? "All levels passed validation."
                : "Validation found issues. Fix the failed entries and run again.";
        }
    }
}
