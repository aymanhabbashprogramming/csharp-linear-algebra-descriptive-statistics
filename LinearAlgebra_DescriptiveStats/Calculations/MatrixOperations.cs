using System;
using System.Globalization;
using System.Text;

namespace LinearAlgebra_DescriptiveStats.Calculations
{
    public static class MatrixOperations
    {
        // Returns the number of rows in the matrix
        public static int Rows(double[,] matrix)
        {
            return matrix.GetLength(0);
        }

        // Returns the number of columns in the matrix
        public static int Columns(double[,] matrix)
        {
            return matrix.GetLength(1);
        }

        // Throws if A and B do not have identical dimensions
        private static void CheckSameSize(double[,] a, double[,] b, string operationName)
        {
            if (Rows(a) != Rows(b) || Columns(a) != Columns(b))
            {
                throw new ArgumentException(
                    operationName + " requires both matrices to have the same size. "
                    + "A is " + Rows(a) + "x" + Columns(a)
                    + ", B is " + Rows(b) + "x" + Columns(b) + ".");
            }
        }

        // Formula: C[i,j] = A[i,j] + B[i,j]
        public static double[,] Add(double[,] a, double[,] b, out string steps)
        {
            CheckSameSize(a, b, "Addition");
            int rows = Rows(a);
            int cols = Columns(a);
            double[,] result = new double[rows, cols];
            StringBuilder sb = new StringBuilder();

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    result[row, col] = a[row, col] + b[row, col];
                    sb.AppendLine("  C[" + (row + 1) + "," + (col + 1) + "] = "
                        + FormatNumber(a[row, col]) + " + " + FormatNumber(b[row, col])
                        + " = " + FormatNumber(result[row, col]));
                }
            }

            steps = sb.ToString().TrimEnd();
            return result;
        }

        // Formula: C[i,j] = A[i,j] - B[i,j]
        public static double[,] Subtract(double[,] a, double[,] b, out string steps)
        {
            CheckSameSize(a, b, "Subtraction");
            int rows = Rows(a);
            int cols = Columns(a);
            double[,] result = new double[rows, cols];
            StringBuilder sb = new StringBuilder();

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    result[row, col] = a[row, col] - b[row, col];
                    sb.AppendLine("  C[" + (row + 1) + "," + (col + 1) + "] = "
                        + FormatNumber(a[row, col]) + " - " + FormatNumber(b[row, col])
                        + " = " + FormatNumber(result[row, col]));
                }
            }

            steps = sb.ToString().TrimEnd();
            return result;
        }

        // Formula: C[i,j] = A[i,j] * B[i,j]  (Hadamard / element-wise product)
        public static double[,] MultiplyElementWise(double[,] a, double[,] b, out string steps)
        {
            CheckSameSize(a, b, "Element-wise multiplication");
            int rows = Rows(a);
            int cols = Columns(a);
            double[,] result = new double[rows, cols];
            StringBuilder sb = new StringBuilder();

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    result[row, col] = a[row, col] * b[row, col];
                    sb.AppendLine("  C[" + (row + 1) + "," + (col + 1) + "] = "
                        + FormatNumber(a[row, col]) + " * " + FormatNumber(b[row, col])
                        + " = " + FormatNumber(result[row, col]));
                }
            }

            steps = sb.ToString().TrimEnd();
            return result;
        }

        // Formula: C[i,j] = A[i,j] / B[i,j]  (B[i,j] must not be zero)
        public static double[,] DivideElementWise(double[,] a, double[,] b, out string steps)
        {
            CheckSameSize(a, b, "Element-wise division");
            int rows = Rows(a);
            int cols = Columns(a);
            double[,] result = new double[rows, cols];
            StringBuilder sb = new StringBuilder();

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    if (b[row, col] == 0)
                    {
                        throw new DivideByZeroException(
                            "Division by zero at B[" + (row + 1) + "," + (col + 1) + "].");
                    }

                    result[row, col] = a[row, col] / b[row, col];
                    sb.AppendLine("  C[" + (row + 1) + "," + (col + 1) + "] = "
                        + FormatNumber(a[row, col]) + " / " + FormatNumber(b[row, col])
                        + " = " + FormatNumber(result[row, col]));
                }
            }

            steps = sb.ToString().TrimEnd();
            return result;
        }

        // Formula: C[i,j] = sum_k( A[i,k] * B[k,j] )   requires cols(A) == rows(B)
        public static double[,] Multiply(double[,] a, double[,] b, out string steps)
        {
            int rowsA = Rows(a);
            int colsA = Columns(a);
            int rowsB = Rows(b);
            int colsB = Columns(b);

            if (colsA != rowsB)
            {
                throw new ArgumentException(
                    "Matrix product requires columns of A (" + colsA
                    + ") to equal rows of B (" + rowsB + ").");
            }

            double[,] result = new double[rowsA, colsB];
            StringBuilder sb = new StringBuilder();

            for (int row = 0; row < rowsA; row++)
            {
                for (int col = 0; col < colsB; col++)
                {
                    double sum = 0;
                    string[] products = new string[colsA];
                    string[] productValues = new string[colsA];

                    for (int k = 0; k < colsA; k++)
                    {
                        double product = a[row, k] * b[k, col];
                        sum += product;
                        products[k] = FormatNumber(a[row, k]) + "*" + FormatNumber(b[k, col]);
                        productValues[k] = FormatNumber(product);
                    }

                    result[row, col] = sum;
                    sb.AppendLine("  C[" + (row + 1) + "," + (col + 1) + "] = "
                        + string.Join(" + ", products) + " = "
                        + string.Join(" + ", productValues) + " = "
                        + FormatNumber(sum));
                }
            }

            steps = sb.ToString().TrimEnd();
            return result;
        }

        // Formula: Aᵀ[i,j] = A[j,i]   rows and columns are swapped
        public static double[,] Transpose(double[,] a, out string steps)
        {
            int rows = Rows(a);
            int cols = Columns(a);
            double[,] result = new double[cols, rows];
            StringBuilder sb = new StringBuilder();

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    result[col, row] = a[row, col];
                    sb.AppendLine("  Aᵀ[" + (col + 1) + "," + (row + 1) + "] = A["
                        + (row + 1) + "," + (col + 1) + "] = " + FormatNumber(a[row, col]));
                }
            }

            steps = sb.ToString().TrimEnd();
            return result;
        }

        // A matrix is square when its row count equals its column count
        public static bool IsSquare(double[,] a)
        {
            return Rows(a) == Columns(a);
        }

        // Identity matrix: I[i,i] = 1 (diagonal entries), I[i,j] = 0 for i ≠ j
        public static double[,] CreateIdentity(int size, out string steps)
        {
            double[,] result = new double[size, size];
            StringBuilder sb = new StringBuilder();

            for (int row = 0; row < size; row++)
            {
                for (int col = 0; col < size; col++)
                {
                    result[row, col] = (row == col) ? 1.0 : 0.0;
                    sb.AppendLine("  I[" + (row + 1) + "," + (col + 1) + "] = "
                        + ((row == col) ? "1  (diagonal)" : "0"));
                }
            }

            steps = sb.ToString().TrimEnd();
            return result;
        }

        // Zero matrix: Z[i,j] = 0 for all i, j
        public static double[,] CreateZero(int rows, int cols, out string steps)
        {
            double[,] result = new double[rows, cols];
            steps = "  All " + (rows * cols) + " entries set to 0.";
            return result;
        }

        // Formats a matrix with aligned columns, e.g. "[   1   2 ]\n[   3   4 ]"
        public static string FormatMatrix(double[,] matrix)
        {
            int rows = Rows(matrix);
            int cols = Columns(matrix);
            string[,] cells = new string[rows, cols];
            int maxWidth = 1;

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    cells[row, col] = FormatNumber(matrix[row, col]);
                    if (cells[row, col].Length > maxWidth)
                        maxWidth = cells[row, col].Length;
                }
            }

            StringBuilder sb = new StringBuilder();
            for (int row = 0; row < rows; row++)
            {
                sb.Append("[");
                for (int col = 0; col < cols; col++)
                {
                    sb.Append(cells[row, col].PadLeft(maxWidth + 2));
                }
                sb.AppendLine("  ]");
            }

            return sb.ToString().TrimEnd();
        }

        // Formats a number without trailing zeros: 5 → "5", 0.25 → "0.25"
        public static string FormatNumber(double number)
        {
            return number.ToString("0.####", CultureInfo.InvariantCulture);
        }
    }
}
