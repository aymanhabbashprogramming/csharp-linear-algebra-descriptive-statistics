using System;
using System.Windows.Forms;
using LinearAlgebra_DescriptiveStats.Calculations;

namespace LinearAlgebra_DescriptiveStats
{
    public partial class Form1 : Form
    {
        private readonly Random _rng = new Random();

        private const string ElementWiseExplanation =
            "Element-wise operation (eleman bazlı): result is a NEW VECTOR of the same length.";

        private const string DotProductExplanation =
            "Dot product (nokta çarpım): result is a SINGLE NUMBER (scalar / skaler).";

        public Form1()
        {
            InitializeComponent();
        }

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
            catch (Exception exception)
            {
                ShowError(exception);
            }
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
            catch (Exception exception)
            {
                ShowError(exception);
            }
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
            catch (Exception exception)
            {
                ShowError(exception);
            }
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
            catch (Exception exception)
            {
                ShowError(exception);
            }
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
            catch (Exception exception)
            {
                ShowError(exception);
            }
        }

        private void buttonVectorClear_Click(object sender, EventArgs e)
        {
            textBoxResult.Text = "";
        }

        private void buttonVectorExample_Click(object sender, EventArgs e)
        {
            textBoxVectorA.Text = "1,2,3";
            textBoxVectorB.Text = "4,5,6";
            textBoxResult.Text = "";
        }

        // ===== MATRIX SECTION =====

        private string SelectedMatrixName => radioButtonApplyToA.Checked ? "A" : "B";
        private DataGridView SelectedMatrixGrid => radioButtonApplyToA.Checked ? dataGridViewMatrixA : dataGridViewMatrixB;

        private void Form1_Load(object sender, EventArgs e)
        {
            ResizeGrid(dataGridViewMatrixA, (int)numericMatrixARows.Value, (int)numericMatrixAColumns.Value);
            ResizeGrid(dataGridViewMatrixB, (int)numericMatrixBRows.Value, (int)numericMatrixBColumns.Value);
        }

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

            // Save existing values before the column rebuild clears them
            string[,] saved = new string[oldRowCount, oldColCount];
            for (int r = 0; r < oldRowCount; r++)
            {
                for (int c = 0; c < oldColCount; c++)
                {
                    object val = grid.Rows[r].Cells[c].Value;
                    saved[r, c] = (val == null || val.ToString() == "") ? "0" : val.ToString();
                }
            }

            // Rebuild columns (this also clears all rows)
            grid.Columns.Clear();
            for (int c = 0; c < newColumnCount; c++)
            {
                DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
                column.HeaderText = "";
                column.Width = 40;
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
                grid.Columns.Add(column);
            }

            // Add rows, then fill each cell
            for (int r = 0; r < newRowCount; r++)
                grid.Rows.Add();

            for (int r = 0; r < newRowCount; r++)
            {
                for (int c = 0; c < newColumnCount; c++)
                {
                    if (r < oldRowCount && c < oldColCount)
                        grid.Rows[r].Cells[c].Value = saved[r, c];
                    else
                        grid.Rows[r].Cells[c].Value = "0";
                }
            }
        }

        // Reads a matrix from a DataGridView; empty cells become 0, non-numeric cells throw
        private double[,] ReadMatrixFromGrid(DataGridView grid, string matrixName)
        {
            int rows = grid.RowCount;
            int cols = grid.ColumnCount;
            double[,] matrix = new double[rows, cols];

            for (int row = 0; row < rows; row++)
            {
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
                            System.Globalization.CultureInfo.InvariantCulture,
                            out number);
                        if (!parsed)
                            throw new ArgumentException(matrixName + " cell [" + (row + 1) + "," + (col + 1) + "]: '"
                                + text + "' is not a number.");
                        matrix[row, col] = number;
                    }
                }
            }
            return matrix;
        }

        // Writes a full result block into textBoxResult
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

                ShowMatrixResult(
                    "Matrix Addition  A + B",
                    "A (" + rowsA + "x" + colsA + ") + B (" + rowsB + "x" + colsB
                        + ") = C (" + rowsA + "x" + colsA + ")",
                    "Both matrices must have the same size.",
                    steps,
                    result,
                    "Element-wise addition: each cell of C equals the corresponding cells of A and B added together.");
            }
            catch (Exception ex)
            {
                textBoxResult.Text = "ERROR: " + ex.Message;
            }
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

                ShowMatrixResult(
                    "Matrix Subtraction  A - B",
                    "A (" + rowsA + "x" + colsA + ") - B (" + rowsB + "x" + colsB
                        + ") = C (" + rowsA + "x" + colsA + ")",
                    "Both matrices must have the same size.",
                    steps,
                    result,
                    "Element-wise subtraction: each cell of C equals the corresponding cell of A minus the corresponding cell of B.");
            }
            catch (Exception ex)
            {
                textBoxResult.Text = "ERROR: " + ex.Message;
            }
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

                ShowMatrixResult(
                    "Element-wise Multiplication  A .* B",
                    "A (" + rowsA + "x" + colsA + ") .* B (" + rowsB + "x" + colsB
                        + ") = C (" + rowsA + "x" + colsA + ")",
                    "Both matrices must have the same size.",
                    steps,
                    result,
                    "Hadamard product: each cell of C equals the product of the corresponding cells of A and B.");
            }
            catch (Exception ex)
            {
                textBoxResult.Text = "ERROR: " + ex.Message;
            }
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

                ShowMatrixResult(
                    "Element-wise Division  A ./ B",
                    "A (" + rowsA + "x" + colsA + ") ./ B (" + rowsB + "x" + colsB
                        + ") = C (" + rowsA + "x" + colsA + ")",
                    "Both matrices must have the same size (and B must have no zero entries).",
                    steps,
                    result,
                    "Element-wise division: each cell of C equals the corresponding cell of A divided by the corresponding cell of B.");
            }
            catch (Exception ex)
            {
                textBoxResult.Text = "ERROR: " + ex.Message;
            }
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

                ShowMatrixResult(
                    "Matrix Product  A × B",
                    "A (" + rowsA + "x" + colsA + ") × B (" + rowsB + "x" + colsB
                        + ") = C (" + rowsC + "x" + colsC + ")",
                    "Columns of A (" + colsA + ") must equal rows of B (" + rowsB + ").",
                    steps,
                    result,
                    "True matrix multiplication: C[i,j] is the dot product of row i of A with column j of B.");
            }
            catch (Exception ex)
            {
                textBoxResult.Text = "ERROR: " + ex.Message;
            }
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

                ShowMatrixResult(
                    "Transpose  " + sel + "ᵀ",
                    sel + " (" + rows + "x" + cols + ") → " + sel + "ᵀ (" + rowsT + "x" + colsT + ")",
                    "The transpose swaps every row with its corresponding column.",
                    steps,
                    result,
                    "Transposing reflects the matrix over its main diagonal: " + sel + "ᵀ[i,j] = " + sel + "[j,i].");
            }
            catch (Exception ex)
            {
                textBoxResult.Text = "ERROR: " + ex.Message;
            }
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

                textBoxResult.Text =
                    "Is " + sel + " Square?" + Environment.NewLine
                    + sel + " is " + rows + "x" + cols + "." + Environment.NewLine
                    + verdict + Environment.NewLine
                    + Environment.NewLine
                    + "A matrix is square when its number of rows equals its number of columns.";
            }
            catch (Exception ex)
            {
                textBoxResult.Text = "ERROR: " + ex.Message;
            }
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

                ShowMatrixResult(
                    "Identity Matrix  I",
                    "I (" + rows + "x" + rows + ") — same size as " + sel,
                    sel + " must be square (" + sel + " is " + rows + "x" + cols + " — ✓). Diagonal = 1, all other entries = 0.",
                    steps,
                    result,
                    "The identity matrix I satisfies " + sel + " × I = I × " + sel + " = " + sel + " for any square matrix " + sel + ".");
            }
            catch (Exception ex)
            {
                textBoxResult.Text = "ERROR: " + ex.Message;
            }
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

                ShowMatrixResult(
                    "Zero Matrix  O",
                    "O (" + rows + "x" + cols + ") — same size as " + sel,
                    "No special rule — the zero matrix has the same dimensions as " + sel + ".",
                    steps,
                    result,
                    "The zero matrix O is the additive identity: " + sel + " + O = O + " + sel + " = " + sel + " for any matrix " + sel + " of the same size.");
            }
            catch (Exception ex)
            {
                textBoxResult.Text = "ERROR: " + ex.Message;
            }
        }

    }
}