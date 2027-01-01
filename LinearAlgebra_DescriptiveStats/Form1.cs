using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using LinearAlgebra_DescriptiveStats.Calculations;
using LinearAlgebra_DescriptiveStats.Data;
using LinearAlgebra_DescriptiveStats.Statistics;

namespace LinearAlgebra_DescriptiveStats
{
    public partial class Form1 : Form
    {
        // ── Shared fields ──────────────────────────────────────────────────────
        private readonly Random _rng = new Random();

        // ── Linear Algebra explanation strings ────────────────────────────────
        private const string ElementWiseExplanation =
            "Element-wise operation (eleman bazlı): result is a NEW VECTOR of the same length.";

        private const string DotProductExplanation =
            "Dot product (nokta çarpım): result is a SINGLE NUMBER (scalar / skaler).";

        // ── Descriptive Statistics fields ─────────────────────────────────────
        private List<StudentRecord> _allRecords = new List<StudentRecord>();
        private StatsResult _populationStats    = new StatsResult();
        private StatsResult _sampleStats        = new StatsResult();
        private bool _statsLoaded               = false;

        // Holds one row's computed numbers so the detail panel can reference them
        private class StatsResult
        {
            public int    Count;
            public double Mean, Median;
            public string ModesText         = "";
            public double GeometricMean;
            public int    GeomSkippedCount;
            public double HarmonicMean;
            public int    HarmSkippedCount;
            public double PopVariance,  SampVariance;
            public double PopStdDev,    SampStdDev;
            public double MinValue,     MaxValue,    RangeValue;
            public double Skewness,     Kurtosis,    PearsonSkewness;
            public double Q1Value,      Q2Value,     Q3Value,  IQRValue;
            public double[] RawValues   = new double[0];
        }

        // ── Constructor ───────────────────────────────────────────────────────
        public Form1()
        {
            InitializeComponent();
        }

        // ── Form Load ─────────────────────────────────────────────────────────
        private void Form1_Load(object sender, EventArgs e)
        {
            // Existing matrix initialisation
            ResizeGrid(dataGridViewMatrixA, (int)numericMatrixARows.Value, (int)numericMatrixAColumns.Value);
            ResizeGrid(dataGridViewMatrixB, (int)numericMatrixBRows.Value, (int)numericMatrixBColumns.Value);

            // Set combo selections BEFORE wiring events so the events don't fire spuriously
            if (comboBoxColumn.SelectedIndex < 0) comboBoxColumn.SelectedIndex = 0;
            if (comboBoxGroup.SelectedIndex  < 0) comboBoxGroup.SelectedIndex  = 0;

            // Wire up Descriptive Statistics events
            buttonLoadData.Click              += ButtonLoadData_Click;
            buttonTakeRandomSample.Click      += ButtonTakeRandomSample_Click;
            buttonStatisticsClear.Click       += ButtonStatisticsClear_Click;
            comboBoxColumn.SelectedIndexChanged += ComboBoxColumnOrGroup_SelectedIndexChanged;
            comboBoxGroup.SelectedIndexChanged  += ComboBoxColumnOrGroup_SelectedIndexChanged;
            radioButtonHistogramPopulation.CheckedChanged += RadioButtonHistogram_CheckedChanged;
            radioButtonHistogramSample.CheckedChanged     += RadioButtonHistogram_CheckedChanged;
            dataGridViewStatistics.CellClick  += DataGridViewStatistics_CellClick;

            // Load CSV once and run the initial Load Data
            try
            {
                _allRecords = CsvLoader.Load();
                ExecuteLoadData();
            }
            catch (Exception loadException)
            {
                textBoxStatisticsOutput.Text = "Error loading StudentsPerformance.csv: "
                                             + loadException.Message;
            }
        }

        // ══════════════════════════════════════════════════════════════════════
        // VECTOR SECTION
        // ══════════════════════════════════════════════════════════════════════

        // Reads both TextBoxes and converts them to number arrays
        private void ReadVectors(out double[] vectorA, out double[] vectorB)
        {
            vectorA = VectorOperations.ParseVector(textBoxVectorA.Text, "Vector A");
            vectorB = VectorOperations.ParseVector(textBoxVectorB.Text, "Vector B");
        }

        // Writes the steps and the explanation into the result box (each on its own line)
        private void ShowResult(string title, string steps, string explanation)
        {
            textBoxResult.Text = title + Environment.NewLine
                                     + steps + Environment.NewLine
                                     + Environment.NewLine
                                     + explanation;
        }

        private void ShowError(Exception exception)
        {
            textBoxResult.Text = "ERROR: " + exception.Message;
        }

        private void buttonVectorAdd_Click(object sender, EventArgs e)
        {
            try
            {
                double[] vectorA;
                double[] vectorB;
                ReadVectors(out vectorA, out vectorB);

                string steps;
                VectorOperations.Add(vectorA, vectorB, out steps);
                ShowResult("A + B =", steps, ElementWiseExplanation);
            }
            catch (Exception exception) { ShowError(exception); }
        }

        private void buttonVectorSubtract_Click(object sender, EventArgs e)
        {
            try
            {
                double[] vectorA;
                double[] vectorB;
                ReadVectors(out vectorA, out vectorB);

                string steps;
                VectorOperations.Subtract(vectorA, vectorB, out steps);
                ShowResult("A - B =", steps, ElementWiseExplanation);
            }
            catch (Exception exception) { ShowError(exception); }
        }

        private void buttonVectorMultiply_Click(object sender, EventArgs e)
        {
            try
            {
                double[] vectorA;
                double[] vectorB;
                ReadVectors(out vectorA, out vectorB);

                string steps;
                VectorOperations.MultiplyElementWise(vectorA, vectorB, out steps);
                ShowResult("A * B (element-wise) =", steps, ElementWiseExplanation);
            }
            catch (Exception exception) { ShowError(exception); }
        }

        private void buttonVectorDivide_Click(object sender, EventArgs e)
        {
            try
            {
                double[] vectorA;
                double[] vectorB;
                ReadVectors(out vectorA, out vectorB);

                string steps;
                VectorOperations.DivideElementWise(vectorA, vectorB, out steps);
                ShowResult("A / B (element-wise) =", steps, ElementWiseExplanation);
            }
            catch (Exception exception) { ShowError(exception); }
        }

        private void buttonVectorDotProduct_Click(object sender, EventArgs e)
        {
            try
            {
                double[] vectorA;
                double[] vectorB;
                ReadVectors(out vectorA, out vectorB);

                string steps;
                VectorOperations.DotProduct(vectorA, vectorB, out steps);
                ShowResult("A · B =", steps, DotProductExplanation);
            }
            catch (Exception exception) { ShowError(exception); }
        }

        private void buttonVectorClear_Click(object sender, EventArgs e)
        {
            textBoxResult.Text = "";
        }

        private void buttonVectorExample_Click(object sender, EventArgs e)
        {
            textBoxVectorA.Text = "1,2,3";
            textBoxVectorB.Text = "4,5,6";
            textBoxResult.Text  = "";
        }

        // ══════════════════════════════════════════════════════════════════════
        // MATRIX SECTION
        // ══════════════════════════════════════════════════════════════════════

        private string SelectedMatrixName => radioButtonApplyToA.Checked ? "A" : "B";
        private DataGridView SelectedMatrixGrid => radioButtonApplyToA.Checked
            ? dataGridViewMatrixA : dataGridViewMatrixB;

        private void numericMatrixARows_ValueChanged(object sender, EventArgs e)
        {
            ResizeGrid(dataGridViewMatrixA, (int)numericMatrixARows.Value, (int)numericMatrixAColumns.Value);
        }

        private void numericMatrixAColumns_ValueChanged(object sender, EventArgs e)
        {
            ResizeGrid(dataGridViewMatrixA, (int)numericMatrixARows.Value, (int)numericMatrixAColumns.Value);
        }

        private void numericMatrixBRows_ValueChanged(object sender, EventArgs e)
        {
            ResizeGrid(dataGridViewMatrixB, (int)numericMatrixBRows.Value, (int)numericMatrixBColumns.Value);
        }

        private void numericMatrixBColumns_ValueChanged(object sender, EventArgs e)
        {
            ResizeGrid(dataGridViewMatrixB, (int)numericMatrixBRows.Value, (int)numericMatrixBColumns.Value);
        }

        // Resizes a DataGridView to the given dimensions; preserves existing values and fills new cells with 0
        private void ResizeGrid(DataGridView grid, int newRowCount, int newColumnCount)
        {
            int oldRowCount = grid.RowCount;
            int oldColCount = grid.ColumnCount;

            string[,] saved = new string[oldRowCount, oldColCount];
            for (int r = 0; r < oldRowCount; r++)
                for (int c = 0; c < oldColCount; c++)
                {
                    object val = grid.Rows[r].Cells[c].Value;
                    saved[r, c] = (val == null || val.ToString() == "") ? "0" : val.ToString();
                }

            grid.Columns.Clear();
            for (int c = 0; c < newColumnCount; c++)
            {
                DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
                column.HeaderText = "";
                column.Width      = 40;
                column.SortMode   = DataGridViewColumnSortMode.NotSortable;
                grid.Columns.Add(column);
            }

            for (int r = 0; r < newRowCount; r++)
                grid.Rows.Add();

            for (int r = 0; r < newRowCount; r++)
                for (int c = 0; c < newColumnCount; c++)
                {
                    if (r < oldRowCount && c < oldColCount)
                        grid.Rows[r].Cells[c].Value = saved[r, c];
                    else
                        grid.Rows[r].Cells[c].Value = "0";
                }
        }

        private double[,] ReadMatrixFromGrid(DataGridView grid, string matrixName)
        {
            int rows = grid.RowCount;
            int cols = grid.ColumnCount;
            double[,] matrix = new double[rows, cols];

            for (int row = 0; row < rows; row++)
                for (int col = 0; col < cols; col++)
                {
                    object cellValue = grid.Rows[row].Cells[col].Value;
                    string text = (cellValue == null) ? "" : cellValue.ToString().Trim();

                    if (text == "")
                    {
                        matrix[row, col] = 0;
                    }
                    else
                    {
                        double number;
                        bool parsed = double.TryParse(text,
                            System.Globalization.NumberStyles.Float,
                            CultureInfo.InvariantCulture,
                            out number);
                        if (!parsed)
                            throw new ArgumentException(matrixName + " cell [" + (row + 1) + ","
                                + (col + 1) + "]: '" + text + "' is not a number.");
                        matrix[row, col] = number;
                    }
                }
            return matrix;
        }

        private void ShowMatrixResult(string title, string sizeInfo, string rule, string steps,
            double[,] resultMatrix, string explanation)
        {
            textBoxResult.Text =
                title + Environment.NewLine
                + sizeInfo + Environment.NewLine
                + "Rule: " + rule + Environment.NewLine
                + "Steps:" + Environment.NewLine
                + steps + Environment.NewLine
                + Environment.NewLine
                + "Result:" + Environment.NewLine
                + MatrixOperations.FormatMatrix(resultMatrix) + Environment.NewLine
                + Environment.NewLine
                + explanation;
        }

        private void buttonMatrixFillRandom_Click(object sender, EventArgs e)
        {
            FillGridRandom(dataGridViewMatrixA);
            FillGridRandom(dataGridViewMatrixB);
            textBoxResult.Text = "";
        }

        private void FillGridRandom(DataGridView grid)
        {
            for (int r = 0; r < grid.RowCount; r++)
                for (int c = 0; c < grid.ColumnCount; c++)
                    grid.Rows[r].Cells[c].Value = _rng.Next(1, 10).ToString();
        }

        private void buttonMatrixAdd_Click(object sender, EventArgs e)
        {
            try
            {
                double[,] a = ReadMatrixFromGrid(dataGridViewMatrixA, "A");
                double[,] b = ReadMatrixFromGrid(dataGridViewMatrixB, "B");
                int rowsA = MatrixOperations.Rows(a), colsA = MatrixOperations.Columns(a);
                int rowsB = MatrixOperations.Rows(b), colsB = MatrixOperations.Columns(b);

                string steps;
                double[,] result = MatrixOperations.Add(a, b, out steps);
                ShowMatrixResult("Matrix Addition  A + B",
                    "A (" + rowsA + "x" + colsA + ") + B (" + rowsB + "x" + colsB + ") = C (" + rowsA + "x" + colsA + ")",
                    "Both matrices must have the same size.", steps, result,
                    "Element-wise addition: each cell of C equals the corresponding cells of A and B added together.");
            }
            catch (Exception ex) { textBoxResult.Text = "ERROR: " + ex.Message; }
        }

        private void buttonMatrixSubtract_Click(object sender, EventArgs e)
        {
            try
            {
                double[,] a = ReadMatrixFromGrid(dataGridViewMatrixA, "A");
                double[,] b = ReadMatrixFromGrid(dataGridViewMatrixB, "B");
                int rowsA = MatrixOperations.Rows(a), colsA = MatrixOperations.Columns(a);
                int rowsB = MatrixOperations.Rows(b), colsB = MatrixOperations.Columns(b);

                string steps;
                double[,] result = MatrixOperations.Subtract(a, b, out steps);
                ShowMatrixResult("Matrix Subtraction  A - B",
                    "A (" + rowsA + "x" + colsA + ") - B (" + rowsB + "x" + colsB + ") = C (" + rowsA + "x" + colsA + ")",
                    "Both matrices must have the same size.", steps, result,
                    "Element-wise subtraction: each cell of C equals the corresponding cell of A minus the corresponding cell of B.");
            }
            catch (Exception ex) { textBoxResult.Text = "ERROR: " + ex.Message; }
        }

        private void buttonMatrixMultiplyElementWise_Click(object sender, EventArgs e)
        {
            try
            {
                double[,] a = ReadMatrixFromGrid(dataGridViewMatrixA, "A");
                double[,] b = ReadMatrixFromGrid(dataGridViewMatrixB, "B");
                int rowsA = MatrixOperations.Rows(a), colsA = MatrixOperations.Columns(a);
                int rowsB = MatrixOperations.Rows(b), colsB = MatrixOperations.Columns(b);

                string steps;
                double[,] result = MatrixOperations.MultiplyElementWise(a, b, out steps);
                ShowMatrixResult("Element-wise Multiplication  A .* B",
                    "A (" + rowsA + "x" + colsA + ") .* B (" + rowsB + "x" + colsB + ") = C (" + rowsA + "x" + colsA + ")",
                    "Both matrices must have the same size.", steps, result,
                    "Hadamard product: each cell of C equals the product of the corresponding cells of A and B.");
            }
            catch (Exception ex) { textBoxResult.Text = "ERROR: " + ex.Message; }
        }

        private void buttonMatrixDivide_Click(object sender, EventArgs e)
        {
            try
            {
                double[,] a = ReadMatrixFromGrid(dataGridViewMatrixA, "A");
                double[,] b = ReadMatrixFromGrid(dataGridViewMatrixB, "B");
                int rowsA = MatrixOperations.Rows(a), colsA = MatrixOperations.Columns(a);
                int rowsB = MatrixOperations.Rows(b), colsB = MatrixOperations.Columns(b);

                string steps;
                double[,] result = MatrixOperations.DivideElementWise(a, b, out steps);
                ShowMatrixResult("Element-wise Division  A ./ B",
                    "A (" + rowsA + "x" + colsA + ") ./ B (" + rowsB + "x" + colsB + ") = C (" + rowsA + "x" + colsA + ")",
                    "Both matrices must have the same size (and B must have no zero entries).", steps, result,
                    "Element-wise division: each cell of C equals the corresponding cell of A divided by the corresponding cell of B.");
            }
            catch (Exception ex) { textBoxResult.Text = "ERROR: " + ex.Message; }
        }

        private void buttonMatrixProduct_Click(object sender, EventArgs e)
        {
            try
            {
                double[,] a = ReadMatrixFromGrid(dataGridViewMatrixA, "A");
                double[,] b = ReadMatrixFromGrid(dataGridViewMatrixB, "B");
                int rowsA = MatrixOperations.Rows(a), colsA = MatrixOperations.Columns(a);
                int rowsB = MatrixOperations.Rows(b), colsB = MatrixOperations.Columns(b);

                string steps;
                double[,] result = MatrixOperations.Multiply(a, b, out steps);
                int rowsC = MatrixOperations.Rows(result), colsC = MatrixOperations.Columns(result);
                ShowMatrixResult("Matrix Product  A × B",
                    "A (" + rowsA + "x" + colsA + ") × B (" + rowsB + "x" + colsB + ") = C (" + rowsC + "x" + colsC + ")",
                    "Columns of A (" + colsA + ") must equal rows of B (" + rowsB + ").", steps, result,
                    "True matrix multiplication: C[i,j] is the dot product of row i of A with column j of B.");
            }
            catch (Exception ex) { textBoxResult.Text = "ERROR: " + ex.Message; }
        }

        private void buttonMatrixTranspose_Click(object sender, EventArgs e)
        {
            try
            {
                string sel = SelectedMatrixName;
                double[,] m = ReadMatrixFromGrid(SelectedMatrixGrid, sel);
                int rows = MatrixOperations.Rows(m), cols = MatrixOperations.Columns(m);

                string steps;
                double[,] result = MatrixOperations.Transpose(m, out steps);
                int rowsT = MatrixOperations.Rows(result), colsT = MatrixOperations.Columns(result);
                ShowMatrixResult("Transpose  " + sel + "ᵀ",
                    sel + " (" + rows + "x" + cols + ") → " + sel + "ᵀ (" + rowsT + "x" + colsT + ")",
                    "The transpose swaps every row with its corresponding column.", steps, result,
                    "Transposing reflects the matrix over its main diagonal: " + sel + "ᵀ[i,j] = " + sel + "[j,i].");
            }
            catch (Exception ex) { textBoxResult.Text = "ERROR: " + ex.Message; }
        }

        private void buttonMatrixIsSquare_Click(object sender, EventArgs e)
        {
            try
            {
                string sel = SelectedMatrixName;
                double[,] m = ReadMatrixFromGrid(SelectedMatrixGrid, sel);
                int rows = MatrixOperations.Rows(m), cols = MatrixOperations.Columns(m);
                bool isSquare = MatrixOperations.IsSquare(m);

                string verdict = isSquare
                    ? "YES — " + sel + " is square (rows = columns = " + rows + ")."
                    : "NO — " + sel + " is not square (rows = " + rows + ", columns = " + cols + ").";

                textBoxResult.Text = "Is " + sel + " Square?" + Environment.NewLine
                    + sel + " is " + rows + "x" + cols + "." + Environment.NewLine
                    + verdict + Environment.NewLine + Environment.NewLine
                    + "A matrix is square when its number of rows equals its number of columns.";
            }
            catch (Exception ex) { textBoxResult.Text = "ERROR: " + ex.Message; }
        }

        private void buttonMatrixIdentity_Click(object sender, EventArgs e)
        {
            try
            {
                string sel = SelectedMatrixName;
                double[,] m = ReadMatrixFromGrid(SelectedMatrixGrid, sel);
                int rows = MatrixOperations.Rows(m), cols = MatrixOperations.Columns(m);

                if (!MatrixOperations.IsSquare(m))
                {
                    textBoxResult.Text = "ERROR: Identity matrix requires a square matrix. "
                        + sel + " is " + rows + "x" + cols + " (rows ≠ columns).";
                    return;
                }

                string steps;
                double[,] result = MatrixOperations.CreateIdentity(rows, out steps);
                ShowMatrixResult("Identity Matrix  I",
                    "I (" + rows + "x" + rows + ") — same size as " + sel,
                    sel + " must be square (" + sel + " is " + rows + "x" + cols + " — ✓). Diagonal = 1, all other entries = 0.",
                    steps, result,
                    "The identity matrix I satisfies " + sel + " × I = I × " + sel + " = " + sel + " for any square matrix " + sel + ".");
            }
            catch (Exception ex) { textBoxResult.Text = "ERROR: " + ex.Message; }
        }

        private void buttonMatrixZero_Click(object sender, EventArgs e)
        {
            try
            {
                string sel = SelectedMatrixName;
                double[,] m = ReadMatrixFromGrid(SelectedMatrixGrid, sel);
                int rows = MatrixOperations.Rows(m), cols = MatrixOperations.Columns(m);

                string steps;
                double[,] result = MatrixOperations.CreateZero(rows, cols, out steps);
                ShowMatrixResult("Zero Matrix  O",
                    "O (" + rows + "x" + cols + ") — same size as " + sel,
                    "No special rule — the zero matrix has the same dimensions as " + sel + ".",
                    steps, result,
                    "The zero matrix O is the additive identity: " + sel + " + O = O + " + sel + " = " + sel + " for any matrix " + sel + " of the same size.");
            }
            catch (Exception ex) { textBoxResult.Text = "ERROR: " + ex.Message; }
        }

        // ══════════════════════════════════════════════════════════════════════
        // DESCRIPTIVE STATISTICS SECTION
        // ══════════════════════════════════════════════════════════════════════

        private void ButtonLoadData_Click(object sender, EventArgs e)
        {
            if (_allRecords.Count == 0)
            {
                textBoxStatisticsOutput.Text = "No data loaded. Check that StudentsPerformance.csv is present.";
                return;
            }
            ExecuteLoadData();
        }

        private void ButtonTakeRandomSample_Click(object sender, EventArgs e)
        {
            if (!_statsLoaded || _populationStats.RawValues.Length == 0) return;

            int sampleSize = (int)numericSampleSize.Value;
            if (sampleSize > _populationStats.Count)
            {
                textBoxStatisticsOutput.Text =
                    "Sample size (" + sampleSize + ") exceeds population size ("
                    + _populationStats.Count + "). Reduce the sample size.";
                return;
            }

            double[] sampleValues = TakeRandomSampleWithoutReplacement(
                _populationStats.RawValues, sampleSize);
            _sampleStats = ComputeStats(sampleValues);

            FillStatisticsTable();
            DrawHistogram();
            textBoxStatisticsOutput.Text = "";
        }

        private void ComboBoxColumnOrGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_allRecords == null || _allRecords.Count == 0) return;
            ExecuteLoadData();
        }

        private void RadioButtonHistogram_CheckedChanged(object sender, EventArgs e)
        {
            if (!_statsLoaded) return;
            DrawHistogram();
        }

        private void ButtonStatisticsClear_Click(object sender, EventArgs e)
        {
            textBoxStatisticsOutput.Text = "";
        }

        private void DataGridViewStatistics_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !_statsLoaded) return;
            textBoxStatisticsOutput.Text = BuildDetailText(e.RowIndex);
        }

        // ── Core logic ────────────────────────────────────────────────────────

        private void ExecuteLoadData()
        {
            string columnName = comboBoxColumn.SelectedItem != null
                ? comboBoxColumn.SelectedItem.ToString() : "math score";
            string groupName = comboBoxGroup.SelectedItem != null
                ? comboBoxGroup.SelectedItem.ToString() : "All students";

            List<StudentRecord> filtered = FilterByGroup(_allRecords, groupName);
            double[] populationValues    = ExtractColumn(filtered, columnName);

            if (populationValues.Length == 0)
            {
                textBoxStatisticsOutput.Text = "No records match the selected group.";
                return;
            }

            _populationStats = ComputeStats(populationValues);

            int sampleSize = (int)numericSampleSize.Value;
            if (sampleSize > _populationStats.Count)
                sampleSize = _populationStats.Count;

            double[] sampleValues = TakeRandomSampleWithoutReplacement(populationValues, sampleSize);
            _sampleStats = ComputeStats(sampleValues);

            _statsLoaded = true;
            FillStatisticsTable();
            DrawHistogram();
            textBoxStatisticsOutput.Text = "";
        }

        // ── Filtering ─────────────────────────────────────────────────────────

        private List<StudentRecord> FilterByGroup(List<StudentRecord> allRecords, string groupName)
        {
            if (groupName == "All students") return allRecords;

            var filtered = new List<StudentRecord>();
            for (int i = 0; i < allRecords.Count; i++)
            {
                StudentRecord record = allRecords[i];
                bool include = false;
                switch (groupName)
                {
                    case "female":                   include = record.Gender          == "female";      break;
                    case "male":                     include = record.Gender          == "male";        break;
                    case "standard lunch":           include = record.Lunch           == "standard";    break;
                    case "free/reduced lunch":       include = record.Lunch           == "free/reduced";break;
                    case "test preparation completed": include = record.TestPreparation == "completed";  break;
                    case "test preparation none":    include = record.TestPreparation == "none";        break;
                }
                if (include) filtered.Add(record);
            }
            return filtered;
        }

        private double[] ExtractColumn(List<StudentRecord> records, string columnName)
        {
            double[] values = new double[records.Count];
            for (int i = 0; i < records.Count; i++)
            {
                switch (columnName)
                {
                    case "math score":    values[i] = records[i].MathScore;    break;
                    case "reading score": values[i] = records[i].ReadingScore; break;
                    case "writing score": values[i] = records[i].WritingScore; break;
                }
            }
            return values;
        }

        // ── Sampling ──────────────────────────────────────────────────────────

        // Simple random sample WITHOUT replacement using a partial Fisher-Yates shuffle
        private double[] TakeRandomSampleWithoutReplacement(double[] population, int sampleSize)
        {
            int numberOfElements = population.Length;
            int[] indices = new int[numberOfElements];
            for (int i = 0; i < numberOfElements; i++) indices[i] = i;

            for (int i = 0; i < sampleSize; i++)
            {
                int j = i + _rng.Next(numberOfElements - i);
                int temporary = indices[i]; indices[i] = indices[j]; indices[j] = temporary;
            }

            double[] sample = new double[sampleSize];
            for (int i = 0; i < sampleSize; i++) sample[i] = population[indices[i]];
            return sample;
        }

        // ── Statistics computation ────────────────────────────────────────────

        private StatsResult ComputeStats(double[] values)
        {
            var result = new StatsResult();
            result.Count     = values.Length;
            result.RawValues = values;

            if (values.Length == 0) return result;

            result.Mean    = DescriptiveStatistics.Mean(values);
            result.Median  = DescriptiveStatistics.Median(values);
            result.ModesText = DescriptiveStatistics.Modes(values);

            int geomSkipped;
            result.GeometricMean  = DescriptiveStatistics.GeometricMean(values, out geomSkipped);
            result.GeomSkippedCount = geomSkipped;

            int harmSkipped;
            result.HarmonicMean   = DescriptiveStatistics.HarmonicMean(values, out harmSkipped);
            result.HarmSkippedCount = harmSkipped;

            result.PopVariance  = DescriptiveStatistics.PopulationVariance(values);
            result.SampVariance = DescriptiveStatistics.SampleVariance(values);
            result.PopStdDev    = DescriptiveStatistics.PopulationStdDev(values);
            result.SampStdDev   = DescriptiveStatistics.SampleStdDev(values);
            result.MinValue     = DescriptiveStatistics.Min(values);
            result.MaxValue     = DescriptiveStatistics.Max(values);
            result.RangeValue   = DescriptiveStatistics.Range(values);
            result.Skewness     = DescriptiveStatistics.Skewness(values);
            result.Kurtosis     = DescriptiveStatistics.Kurtosis(values);
            result.PearsonSkewness = DescriptiveStatistics.PearsonSkewness(values);
            result.Q1Value      = DescriptiveStatistics.Q1(values);
            result.Q2Value      = DescriptiveStatistics.Q2(values);
            result.Q3Value      = DescriptiveStatistics.Q3(values);
            result.IQRValue     = DescriptiveStatistics.IQR(values);

            return result;
        }

        // ── Table ─────────────────────────────────────────────────────────────

        private void FillStatisticsTable()
        {
            dataGridViewStatistics.Rows.Clear();
            colPopulation.HeaderText = "Population (N=" + _populationStats.Count + ")";
            colSample.HeaderText     = "Sample (n="     + _sampleStats.Count     + ")";

            // Central Tendency
            dataGridViewStatistics.Rows.Add("Central Tendency", "Mean",
                F(_populationStats.Mean),          F(_sampleStats.Mean));
            dataGridViewStatistics.Rows.Add("Central Tendency", "Median",
                F(_populationStats.Median),        F(_sampleStats.Median));
            dataGridViewStatistics.Rows.Add("Central Tendency", "Mode",
                _populationStats.ModesText,        _sampleStats.ModesText);
            dataGridViewStatistics.Rows.Add("Central Tendency", "Geometric Mean",
                F(_populationStats.GeometricMean), F(_sampleStats.GeometricMean));
            dataGridViewStatistics.Rows.Add("Central Tendency", "Harmonic Mean",
                F(_populationStats.HarmonicMean),  F(_sampleStats.HarmonicMean));

            // Variability — Population column ÷N, Sample column ÷(n−1)
            dataGridViewStatistics.Rows.Add("Variability", "Variance",
                F(_populationStats.PopVariance),   F(_sampleStats.SampVariance));
            dataGridViewStatistics.Rows.Add("Variability", "Std Deviation",
                F(_populationStats.PopStdDev),     F(_sampleStats.SampStdDev));
            dataGridViewStatistics.Rows.Add("Variability", "Range (Min–Max)",
                F(_populationStats.MinValue) + " – " + F(_populationStats.MaxValue),
                F(_sampleStats.MinValue)     + " – " + F(_sampleStats.MaxValue));

            // Shape
            dataGridViewStatistics.Rows.Add("Shape", "Skewness",
                F(_populationStats.Skewness),       F(_sampleStats.Skewness));
            dataGridViewStatistics.Rows.Add("Shape", "Kurtosis",
                F(_populationStats.Kurtosis),       F(_sampleStats.Kurtosis));
            dataGridViewStatistics.Rows.Add("Shape", "Pearson Skewness",
                F(_populationStats.PearsonSkewness),F(_sampleStats.PearsonSkewness));

            // Percentiles
            dataGridViewStatistics.Rows.Add("Percentiles", "Q1 / Q2 / Q3",
                F(_populationStats.Q1Value) + " / " + F(_populationStats.Q2Value) + " / " + F(_populationStats.Q3Value),
                F(_sampleStats.Q1Value)     + " / " + F(_sampleStats.Q2Value)     + " / " + F(_sampleStats.Q3Value));
            dataGridViewStatistics.Rows.Add("Percentiles", "IQR",
                F(_populationStats.IQRValue), F(_sampleStats.IQRValue));
        }

        // Format a double to 2 decimal places; NaN/Infinity → "N/A"
        private static string F(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) return "N/A";
            return value.ToString("F2", CultureInfo.InvariantCulture);
        }

        // Format a double to 4 decimal places; NaN/Infinity → "N/A"
        private static string F4(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) return "N/A";
            return value.ToString("F4", CultureInfo.InvariantCulture);
        }

        // ── Histogram ─────────────────────────────────────────────────────────

        private void DrawHistogram()
        {
            chartHistogram.Series.Clear();
            chartHistogram.ChartAreas[0].AxisX.StripLines.Clear();
            chartHistogram.Titles.Clear();

            // Reset any previously fixed Y axis scale (NaN = automatic)
            Axis axisY = chartHistogram.ChartAreas[0].AxisY;
            axisY.Maximum  = double.NaN;
            axisY.Interval = 0;

            double[] data = radioButtonHistogramPopulation.Checked
                ? _populationStats.RawValues : _sampleStats.RawValues;

            if (data == null || data.Length == 0) return;

            string columnName = comboBoxColumn.SelectedItem != null
                ? comboBoxColumn.SelectedItem.ToString() : "";
            string groupName = comboBoxGroup.SelectedItem != null
                ? comboBoxGroup.SelectedItem.ToString() : "";
            string datasetLabel = radioButtonHistogramPopulation.Checked
                ? "Population (N=" + data.Length + ")"
                : "Sample (n=" + data.Length + ")";

            // Count values into 10 bins of width 10 (0–10, 10–20, ..., 90–100)
            int[] binCounts = new int[10];
            string[] binLabels = { "0-10","10-20","20-30","30-40","40-50",
                                   "50-60","60-70","70-80","80-90","90-100" };

            for (int i = 0; i < data.Length; i++)
            {
                int binIndex = Math.Min((int)(data[i] / 10.0), 9);
                binCounts[binIndex]++;
            }

            // Scale the Y axis to the tallest bar, with about 5 grid lines.
            // The step is the smallest 1, 2 or 5 (x 10^k) giving at most 5 intervals.
            int tallest = 0;
            foreach (int count in binCounts)
                tallest = Math.Max(tallest, count);

            int magnitude = 1;
            while (10 * magnitude * 5 < tallest)
                magnitude *= 10;

            int step = tallest <= 5 * magnitude     ? magnitude
                     : tallest <= 5 * 2 * magnitude ? 2 * magnitude
                     : tallest <= 5 * 5 * magnitude ? 5 * magnitude
                                                    : 10 * magnitude;

            axisY.Minimum  = 0;
            axisY.Maximum  = Math.Ceiling(tallest / (double)step) * step;
            axisY.Interval = step;

            // Bars series
            var histogramSeries = new Series("Scores");
            histogramSeries.ChartType          = SeriesChartType.Column;
            histogramSeries.ChartArea          = "ChartArea1";
            histogramSeries.Color              = Color.SteelBlue;
            histogramSeries.IsVisibleInLegend  = false;
            for (int i = 0; i < 10; i++)
                histogramSeries.Points.AddXY(binLabels[i], binCounts[i]);
            chartHistogram.Series.Add(histogramSeries);

            double mean   = DescriptiveStatistics.Mean(data);
            double median = DescriptiveStatistics.Median(data);

            // Add thin StripLines for mean (red) and median (green) on the category X axis
            chartHistogram.ChartAreas[0].AxisX.StripLines.Add(
                MakeStripLine(ScoreToChartX(mean),   Color.Red));
            chartHistogram.ChartAreas[0].AxisX.StripLines.Add(
                MakeStripLine(ScoreToChartX(median), Color.Green));

            // Dummy series for the legend (single empty point, invisible bar)
            var meanLegendSeries = new Series("Mean = " + F(mean));
            meanLegendSeries.ChartType = SeriesChartType.Column;
            meanLegendSeries.ChartArea = "ChartArea1";
            meanLegendSeries.Color     = Color.Red;
            meanLegendSeries.Points.Add(new DataPoint(0, 0) { IsEmpty = true });
            chartHistogram.Series.Add(meanLegendSeries);

            var medianLegendSeries = new Series("Median = " + F(median));
            medianLegendSeries.ChartType = SeriesChartType.Column;
            medianLegendSeries.ChartArea = "ChartArea1";
            medianLegendSeries.Color     = Color.Green;
            medianLegendSeries.Points.Add(new DataPoint(0, 0) { IsEmpty = true });
            chartHistogram.Series.Add(medianLegendSeries);

            // Chart area labels
            chartHistogram.ChartAreas[0].AxisX.Title = "Score Range";
            chartHistogram.ChartAreas[0].AxisY.Title = "Count";
            chartHistogram.ChartAreas[0].AxisX.MajorGrid.Enabled = false;

            // Title
            chartHistogram.Titles.Add(new Title(columnName + "  |  " + groupName + "  |  " + datasetLabel));
        }

        // Converts a score value to the chart's internal X position for category axes
        // Category at bin index k (0-based) has centre at internal position k+1.
        private static double ScoreToChartX(double score)
        {
            int    binIndex = Math.Min((int)(score / 10.0), 9);
            double fraction = (score - binIndex * 10.0) / 10.0;
            return (binIndex + 1) + (fraction - 0.5);
        }

        private static StripLine MakeStripLine(double chartX, Color color)
        {
            var strip = new StripLine();
            strip.Interval       = 0;          // appear only once
            strip.IntervalOffset = chartX - 0.03;
            strip.StripWidth     = 0.06;
            strip.BackColor      = color;
            return strip;
        }

        // ── Detail text panel ─────────────────────────────────────────────────

        private string BuildDetailText(int rowIndex)
        {
            if (!_statsLoaded) return "";

            StatsResult pop  = _populationStats;
            StatsResult samp = _sampleStats;
            var sb = new StringBuilder();

            switch (rowIndex)
            {
                case 0: // Mean
                {
                    double popSum  = 0.0; for (int i = 0; i < pop.RawValues.Length;  i++) popSum  += pop.RawValues[i];
                    double sampSum = 0.0; for (int i = 0; i < samp.RawValues.Length; i++) sampSum += samp.RawValues[i];

                    sb.AppendLine("── Mean ────────────────────────────────────────────────────");
                    sb.AppendLine("Formula: Mean = (x₁ + x₂ + ... + xₙ) / N");
                    sb.AppendLine();
                    sb.AppendLine("Population (N=" + pop.Count + "):");
                    sb.AppendLine("  Sum = " + F(popSum) + ",  N = " + pop.Count);
                    sb.AppendLine("  Mean = " + F(popSum) + " / " + pop.Count + " = " + F(pop.Mean));
                    sb.AppendLine();
                    sb.AppendLine("Sample (n=" + samp.Count + "):");
                    sb.AppendLine("  Sum = " + F(sampSum) + ",  n = " + samp.Count);
                    sb.AppendLine("  Mean = " + F(sampSum) + " / " + samp.Count + " = " + F(samp.Mean));
                    sb.AppendLine();
                    sb.AppendLine("Population: " + F(pop.Mean) + "  |  Sample: " + F(samp.Mean)
                        + "  |  Difference: " + F(pop.Mean - samp.Mean));
                    sb.AppendLine();
                    sb.AppendLine("Interpretation:");
                    if (pop.Mean > pop.Median + 0.5)
                        sb.AppendLine("  Mean (" + F(pop.Mean) + ") > Median (" + F(pop.Median)
                            + ") → right-skewed distribution (sağa çarpık) — longer right tail.");
                    else if (pop.Mean < pop.Median - 0.5)
                        sb.AppendLine("  Mean (" + F(pop.Mean) + ") < Median (" + F(pop.Median)
                            + ") → left-skewed distribution (sola çarpık) — longer left tail.");
                    else
                        sb.AppendLine("  Mean (" + F(pop.Mean) + ") ≈ Median (" + F(pop.Median)
                            + ") → approximately symmetric distribution.");
                    break;
                }
                case 1: // Median
                {
                    sb.AppendLine("── Median ──────────────────────────────────────────────────");
                    sb.AppendLine("Formula: Sort values ascending.");
                    sb.AppendLine("  N odd  → Median = sorted[N/2]");
                    sb.AppendLine("  N even → Median = (sorted[N/2 − 1] + sorted[N/2]) / 2");
                    sb.AppendLine();
                    if (pop.Count % 2 == 1)
                        sb.AppendLine("Population (N=" + pop.Count + ") is odd → Median = sorted["
                            + (pop.Count / 2) + "] = " + F(pop.Median));
                    else
                        sb.AppendLine("Population (N=" + pop.Count + ") is even → Median = (sorted["
                            + (pop.Count / 2 - 1) + "] + sorted[" + (pop.Count / 2) + "]) / 2 = " + F(pop.Median));
                    if (samp.Count % 2 == 1)
                        sb.AppendLine("Sample     (n=" + samp.Count + ") is odd  → Median = " + F(samp.Median));
                    else
                        sb.AppendLine("Sample     (n=" + samp.Count + ") is even → Median = " + F(samp.Median));
                    sb.AppendLine();
                    sb.AppendLine("Population: " + F(pop.Median) + "  |  Sample: " + F(samp.Median)
                        + "  |  Difference: " + F(pop.Median - samp.Median));
                    sb.AppendLine();
                    sb.AppendLine("Interpretation:");
                    sb.AppendLine("  50% of scores fall below " + F(pop.Median) + " and 50% above.");
                    sb.AppendLine("  Median is robust to outliers — unlike Mean, it is unaffected by extreme values.");
                    break;
                }
                case 2: // Mode
                {
                    sb.AppendLine("── Mode ────────────────────────────────────────────────────");
                    sb.AppendLine("Formula: The value(s) that appear most often.");
                    sb.AppendLine("  \"no mode\" when every value appears exactly once.");
                    sb.AppendLine();
                    sb.AppendLine("Population (N=" + pop.Count + "):  " + pop.ModesText);
                    sb.AppendLine("Sample     (n=" + samp.Count + "):  " + samp.ModesText);
                    sb.AppendLine();
                    sb.AppendLine("Interpretation:");
                    sb.AppendLine("  Mode is the most common score. Multiple modes indicate a multimodal distribution.");
                    sb.AppendLine("  For integer scores the mode is exact; non-integer modes are rounded to 2 decimals.");
                    break;
                }
                case 3: // Geometric Mean
                {
                    double popLogSum = 0.0;
                    int popValid = 0;
                    for (int i = 0; i < pop.RawValues.Length; i++)
                        if (pop.RawValues[i] > 0) { popLogSum += Math.Log(pop.RawValues[i]); popValid++; }

                    sb.AppendLine("── Geometric Mean ──────────────────────────────────────────");
                    sb.AppendLine("Formula: GM = (ˣ₁ × x₂ × ... × xₙ)^(1/N) = exp(Σ ln(xᵢ) / N)");
                    sb.AppendLine("  Values ≤ 0 are excluded (cannot compute ln of non-positive).");
                    sb.AppendLine();
                    sb.AppendLine("Population (N=" + pop.Count + "):");
                    sb.AppendLine("  Skipped " + pop.GeomSkippedCount + " zero/negative value(s).  Valid count = " + popValid);
                    sb.AppendLine("  Σ ln(xᵢ) = " + F4(popLogSum) + ",  valid N = " + popValid);
                    sb.AppendLine("  GM = exp(" + F4(popLogSum) + " / " + popValid + ") = " + F(pop.GeometricMean));
                    sb.AppendLine();
                    sb.AppendLine("Sample     (n=" + samp.Count + "):");
                    sb.AppendLine("  Skipped " + samp.GeomSkippedCount + " zero/negative value(s).  GM = " + F(samp.GeometricMean));
                    sb.AppendLine();
                    sb.AppendLine("Population: " + F(pop.GeometricMean) + "  |  Sample: " + F(samp.GeometricMean)
                        + "  |  Difference: " + F(pop.GeometricMean - samp.GeometricMean));
                    sb.AppendLine();
                    sb.AppendLine("Interpretation:");
                    sb.AppendLine("  Geometric mean is appropriate for data with ratios or multiplicative effects.");
                    sb.AppendLine("  It is always ≤ arithmetic mean (AM–GM inequality).");
                    if (pop.GeomSkippedCount > 0)
                        sb.AppendLine("  " + pop.GeomSkippedCount + " zero/negative value(s) were excluded from the population.");
                    break;
                }
                case 4: // Harmonic Mean
                {
                    double popReciprocalSum = 0.0;
                    int popValid = 0;
                    for (int i = 0; i < pop.RawValues.Length; i++)
                        if (pop.RawValues[i] != 0) { popReciprocalSum += 1.0 / pop.RawValues[i]; popValid++; }

                    sb.AppendLine("── Harmonic Mean ───────────────────────────────────────────");
                    sb.AppendLine("Formula: HM = N / (1/x₁ + 1/x₂ + ... + 1/xₙ)");
                    sb.AppendLine("  Values = 0 are excluded (division by zero).");
                    sb.AppendLine();
                    sb.AppendLine("Population (N=" + pop.Count + "):");
                    sb.AppendLine("  Skipped " + pop.HarmSkippedCount + " zero(s).  Valid count = " + popValid);
                    sb.AppendLine("  Σ (1/xᵢ) = " + F4(popReciprocalSum));
                    sb.AppendLine("  HM = " + popValid + " / " + F4(popReciprocalSum) + " = " + F(pop.HarmonicMean));
                    sb.AppendLine();
                    sb.AppendLine("Sample     (n=" + samp.Count + "):");
                    sb.AppendLine("  Skipped " + samp.HarmSkippedCount + " zero(s).  HM = " + F(samp.HarmonicMean));
                    sb.AppendLine();
                    sb.AppendLine("Population: " + F(pop.HarmonicMean) + "  |  Sample: " + F(samp.HarmonicMean)
                        + "  |  Difference: " + F(pop.HarmonicMean - samp.HarmonicMean));
                    sb.AppendLine();
                    sb.AppendLine("Interpretation:");
                    sb.AppendLine("  Harmonic mean is best for averaging rates (e.g., speeds, frequencies).");
                    sb.AppendLine("  Ordering: Harmonic Mean ≤ Geometric Mean ≤ Arithmetic Mean.");
                    if (pop.HarmSkippedCount > 0)
                        sb.AppendLine("  " + pop.HarmSkippedCount + " zero(s) were excluded from the population.");
                    break;
                }
                case 5: // Variance
                {
                    double popSumSqDev = 0.0;
                    for (int i = 0; i < pop.RawValues.Length; i++) { double d = pop.RawValues[i] - pop.Mean; popSumSqDev += d * d; }
                    double sampSumSqDev = 0.0;
                    for (int i = 0; i < samp.RawValues.Length; i++) { double d = samp.RawValues[i] - samp.Mean; sampSumSqDev += d * d; }

                    sb.AppendLine("── Variance ────────────────────────────────────────────────");
                    sb.AppendLine("Population variance (÷N):   σ² = Σ(xᵢ − μ)² / N");
                    sb.AppendLine("Sample variance     (÷n−1): s² = Σ(xᵢ − x̄)² / (n−1)  [Bessel's correction]");
                    sb.AppendLine();
                    sb.AppendLine("Population column (÷N,  N=" + pop.Count + "):");
                    sb.AppendLine("  Σ(xᵢ − μ)² = " + F(popSumSqDev));
                    sb.AppendLine("  σ² = " + F(popSumSqDev) + " / " + pop.Count + " = " + F(pop.PopVariance));
                    sb.AppendLine();
                    sb.AppendLine("Sample column (÷(n−1),  n=" + samp.Count + "):");
                    sb.AppendLine("  Σ(xᵢ − x̄)² = " + F(sampSumSqDev));
                    sb.AppendLine("  s² = " + F(sampSumSqDev) + " / " + (samp.Count - 1) + " = " + F(samp.SampVariance));
                    sb.AppendLine();
                    sb.AppendLine("Population σ²: " + F(pop.PopVariance) + "  |  Sample s²: " + F(samp.SampVariance)
                        + "  |  Difference: " + F(pop.PopVariance - samp.SampVariance));
                    sb.AppendLine();
                    sb.AppendLine("Interpretation:");
                    sb.AppendLine("  Population variance (÷N) is used when you have all data (the whole population).");
                    sb.AppendLine("  Sample variance (÷n−1) is used when estimating from a sample; Bessel's correction");
                    sb.AppendLine("  makes it an unbiased estimator of the true population variance.");
                    sb.AppendLine("  Note: pandas .var() uses ÷(n−1) by default (ddof=1).");
                    break;
                }
                case 6: // Std Deviation
                {
                    sb.AppendLine("── Standard Deviation ──────────────────────────────────────");
                    sb.AppendLine("Population σ = √(σ²)   |   Sample s = √(s²)");
                    sb.AppendLine();
                    sb.AppendLine("Population: σ = √(" + F(pop.PopVariance) + ") = " + F(pop.PopStdDev));
                    sb.AppendLine("Sample:     s = √(" + F(samp.SampVariance) + ") = " + F(samp.SampStdDev));
                    sb.AppendLine();
                    sb.AppendLine("Population: " + F(pop.PopStdDev) + "  |  Sample: " + F(samp.SampStdDev)
                        + "  |  Difference: " + F(pop.PopStdDev - samp.SampStdDev));
                    sb.AppendLine();
                    sb.AppendLine("Interpretation:");
                    sb.AppendLine("  Standard deviation measures the average spread of data around the mean.");
                    sb.AppendLine("  Population σ uses ÷N; Sample s uses ÷(n−1).");
                    sb.AppendLine("  For a normal distribution ~68% of data lies within ±1σ of the mean,");
                    sb.AppendLine("  ~95% within ±2σ, and ~99.7% within ±3σ.");
                    break;
                }
                case 7: // Range
                {
                    sb.AppendLine("── Range ───────────────────────────────────────────────────");
                    sb.AppendLine("Formula: Range = Max − Min");
                    sb.AppendLine();
                    sb.AppendLine("Population (N=" + pop.Count + "):");
                    sb.AppendLine("  Min = " + F(pop.MinValue) + ",  Max = " + F(pop.MaxValue));
                    sb.AppendLine("  Range = " + F(pop.MaxValue) + " − " + F(pop.MinValue) + " = " + F(pop.RangeValue));
                    sb.AppendLine();
                    sb.AppendLine("Sample     (n=" + samp.Count + "):");
                    sb.AppendLine("  Min = " + F(samp.MinValue) + ",  Max = " + F(samp.MaxValue));
                    sb.AppendLine("  Range = " + F(samp.MaxValue) + " − " + F(samp.MinValue) + " = " + F(samp.RangeValue));
                    sb.AppendLine();
                    sb.AppendLine("Population: " + F(pop.MinValue) + " – " + F(pop.MaxValue)
                        + "  |  Sample: " + F(samp.MinValue) + " – " + F(samp.MaxValue));
                    sb.AppendLine();
                    sb.AppendLine("Interpretation:");
                    sb.AppendLine("  Range is the simplest measure of spread but is very sensitive to outliers.");
                    sb.AppendLine("  The full score span in the population is "
                        + F(pop.MinValue) + " to " + F(pop.MaxValue) + ".");
                    break;
                }
                case 8: // Skewness
                {
                    sb.AppendLine("── Skewness (pandas .skew()) ───────────────────────────────");
                    sb.AppendLine("Formula: G₁ = [n / ((n−1)(n−2))] × Σ[(xᵢ − x̄) / s]³");
                    sb.AppendLine("  Adjusted Fisher-Pearson, bias-corrected; identical to pandas .skew().");
                    sb.AppendLine();
                    sb.AppendLine("Population (N=" + pop.Count + "):  G₁ = " + F4(pop.Skewness));
                    sb.AppendLine("Sample     (n=" + samp.Count + "):  G₁ = " + F4(samp.Skewness));
                    sb.AppendLine("Difference: " + F4(pop.Skewness - samp.Skewness));
                    sb.AppendLine();
                    sb.AppendLine("Interpretation (population):");
                    if (double.IsNaN(pop.Skewness))
                    {
                        sb.AppendLine("  N/A — requires at least 3 observations.");
                    }
                    else if (pop.Skewness > 0.5)
                        sb.AppendLine("  " + F4(pop.Skewness) + " > 0 → right-skewed (sağa çarpık): long right tail, most data left of mean.");
                    else if (pop.Skewness < -0.5)
                        sb.AppendLine("  " + F4(pop.Skewness) + " < 0 → left-skewed (sola çarpık): long left tail, most data right of mean.");
                    else
                        sb.AppendLine("  " + F4(pop.Skewness) + " ≈ 0 → approximately symmetric distribution.");
                    break;
                }
                case 9: // Kurtosis
                {
                    sb.AppendLine("── Kurtosis (pandas .kurt()) ───────────────────────────────");
                    sb.AppendLine("Formula: K = [(n(n+1)) / ((n−1)(n−2)(n−3))] × Σ[(xᵢ−x̄)/s]⁴");
                    sb.AppendLine("              − [3(n−1)²] / [(n−2)(n−3)]");
                    sb.AppendLine("  Bias-corrected, excess kurtosis: normal distribution = 0.");
                    sb.AppendLine("  Identical to pandas .kurt().");
                    sb.AppendLine();
                    sb.AppendLine("Population (N=" + pop.Count + "):  K = " + F4(pop.Kurtosis));
                    sb.AppendLine("Sample     (n=" + samp.Count + "):  K = " + F4(samp.Kurtosis));
                    sb.AppendLine("Difference: " + F4(pop.Kurtosis - samp.Kurtosis));
                    sb.AppendLine();
                    sb.AppendLine("Interpretation (population):");
                    if (double.IsNaN(pop.Kurtosis))
                    {
                        sb.AppendLine("  N/A — requires at least 4 observations.");
                    }
                    else if (pop.Kurtosis > 1.0)
                        sb.AppendLine("  " + F4(pop.Kurtosis) + " > 0 → leptokurtic (sivri/peaked): heavier tails, sharper peak than normal.");
                    else if (pop.Kurtosis < -1.0)
                        sb.AppendLine("  " + F4(pop.Kurtosis) + " < 0 → platykurtic (basık/flat): lighter tails, flatter than normal.");
                    else
                        sb.AppendLine("  " + F4(pop.Kurtosis) + " between −1 and +1 → close to normal (mesokurtic).");
                    break;
                }
                case 10: // Pearson Skewness
                {
                    sb.AppendLine("── Pearson Skewness ────────────────────────────────────────");
                    sb.AppendLine("Formula: Pearson Skewness = 3 × (Mean − Median) / StdDev");
                    sb.AppendLine();
                    sb.AppendLine("Population (N=" + pop.Count + "):");
                    sb.AppendLine("  3 × (" + F(pop.Mean) + " − " + F(pop.Median) + ") / " + F(pop.PopStdDev));
                    sb.AppendLine("  = 3 × " + F4(pop.Mean - pop.Median) + " / " + F(pop.PopStdDev)
                        + " = " + F4(pop.PearsonSkewness));
                    sb.AppendLine();
                    sb.AppendLine("Sample     (n=" + samp.Count + "):");
                    sb.AppendLine("  3 × (" + F(samp.Mean) + " − " + F(samp.Median) + ") / " + F(samp.SampStdDev)
                        + " = " + F4(samp.PearsonSkewness));
                    sb.AppendLine();
                    sb.AppendLine("Population: " + F4(pop.PearsonSkewness)
                        + "  |  Sample: " + F4(samp.PearsonSkewness)
                        + "  |  Difference: " + F4(pop.PearsonSkewness - samp.PearsonSkewness));
                    sb.AppendLine();
                    sb.AppendLine("Interpretation:");
                    sb.AppendLine("  Alternative to Fisher-Pearson; easier to compute by hand.");
                    if (pop.PearsonSkewness > 0.1)
                        sb.AppendLine("  " + F4(pop.PearsonSkewness) + " > 0 → right-skewed (sağa çarpık).");
                    else if (pop.PearsonSkewness < -0.1)
                        sb.AppendLine("  " + F4(pop.PearsonSkewness) + " < 0 → left-skewed (sola çarpık).");
                    else
                        sb.AppendLine("  " + F4(pop.PearsonSkewness) + " ≈ 0 → approximately symmetric.");
                    sb.AppendLine("  Typical range: |Pearson skewness| ≤ 3.");
                    break;
                }
                case 11: // Q1 / Q2 / Q3
                {
                    sb.AppendLine("── Percentiles (Q1 / Q2 / Q3) ─────────────────────────────");
                    sb.AppendLine("Formula: linear interpolation (matches numpy/pandas default):");
                    sb.AppendLine("  index = (p/100) × (N−1)");
                    sb.AppendLine("  result = sorted[⌊index⌋] + fraction × (sorted[⌈index⌉] − sorted[⌊index⌋])");
                    sb.AppendLine();
                    sb.AppendLine("Population (N=" + pop.Count + "):");

                    double popQ1Idx = 0.25 * (pop.Count - 1);
                    double popQ2Idx = 0.50 * (pop.Count - 1);
                    double popQ3Idx = 0.75 * (pop.Count - 1);
                    sb.AppendLine("  Q1 (p=25): index = " + F4(popQ1Idx) + "  →  Q1 = " + F(pop.Q1Value));
                    sb.AppendLine("  Q2 (p=50): index = " + F4(popQ2Idx) + "  →  Q2 = " + F(pop.Q2Value) + "  (= Median)");
                    sb.AppendLine("  Q3 (p=75): index = " + F4(popQ3Idx) + "  →  Q3 = " + F(pop.Q3Value));
                    sb.AppendLine();
                    sb.AppendLine("Sample     (n=" + samp.Count + "):");
                    sb.AppendLine("  Q1 = " + F(samp.Q1Value) + "  |  Q2 = " + F(samp.Q2Value) + "  |  Q3 = " + F(samp.Q3Value));
                    sb.AppendLine();
                    sb.AppendLine("Population: " + F(pop.Q1Value) + " / " + F(pop.Q2Value) + " / " + F(pop.Q3Value)
                        + "  |  Sample: " + F(samp.Q1Value) + " / " + F(samp.Q2Value) + " / " + F(samp.Q3Value));
                    sb.AppendLine();
                    sb.AppendLine("Interpretation:");
                    sb.AppendLine("  Q1: 25% of scores fall below " + F(pop.Q1Value));
                    sb.AppendLine("  Q2: 50% of scores fall below " + F(pop.Q2Value) + "  (this is the median)");
                    sb.AppendLine("  Q3: 75% of scores fall below " + F(pop.Q3Value));
                    sb.AppendLine("  The box in a box-plot spans Q1 to Q3.");
                    break;
                }
                case 12: // IQR
                {
                    sb.AppendLine("── IQR (Interquartile Range) ───────────────────────────────");
                    sb.AppendLine("Formula: IQR = Q3 − Q1");
                    sb.AppendLine();
                    sb.AppendLine("Population (N=" + pop.Count + "):");
                    sb.AppendLine("  IQR = " + F(pop.Q3Value) + " − " + F(pop.Q1Value) + " = " + F(pop.IQRValue));
                    sb.AppendLine();
                    sb.AppendLine("Sample     (n=" + samp.Count + "):");
                    sb.AppendLine("  IQR = " + F(samp.Q3Value) + " − " + F(samp.Q1Value) + " = " + F(samp.IQRValue));
                    sb.AppendLine();
                    sb.AppendLine("Population: " + F(pop.IQRValue) + "  |  Sample: " + F(samp.IQRValue)
                        + "  |  Difference: " + F(pop.IQRValue - samp.IQRValue));
                    sb.AppendLine();
                    sb.AppendLine("Interpretation:");
                    sb.AppendLine("  IQR measures the spread of the middle 50% of scores.");
                    sb.AppendLine("  It is robust to outliers (unlike range or variance).");
                    sb.AppendLine("  Outlier boundary — 1.5 × IQR rule (population):");
                    double lowerFence = pop.Q1Value - 1.5 * pop.IQRValue;
                    double upperFence = pop.Q3Value + 1.5 * pop.IQRValue;
                    sb.AppendLine("    Lower fence = Q1 − 1.5×IQR = " + F(pop.Q1Value)
                        + " − " + F(1.5 * pop.IQRValue) + " = " + F(lowerFence));
                    sb.AppendLine("    Upper fence = Q3 + 1.5×IQR = " + F(pop.Q3Value)
                        + " + " + F(1.5 * pop.IQRValue) + " = " + F(upperFence));
                    break;
                }
                default:
                    sb.AppendLine("Click a row to see details.");
                    break;
            }

            return sb.ToString();
        }
    }
}
