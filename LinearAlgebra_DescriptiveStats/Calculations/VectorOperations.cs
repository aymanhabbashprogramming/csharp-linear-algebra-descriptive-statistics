using System;
using System.Globalization;

namespace LinearAlgebra_DescriptiveStats.Calculations
{
    // Vektör işlemleri (Vector operations)
    public static class VectorOperations
    {
        // Converts text like "1,2,3" into a number array: {1, 2, 3}
        public static double[] ParseVector(string text, string vectorName)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentException(vectorName + " is empty.");
            }

            string[] parts = text.Split(',');
            double[] values = new double[parts.Length];

            for (int index = 0; index < parts.Length; index++)
            {
                string part = parts[index].Trim();
                double number;
                bool isNumber = double.TryParse(part, NumberStyles.Float, CultureInfo.InvariantCulture, out number);

                if (isNumber == false)
                {
                    throw new ArgumentException(vectorName + ": '" + part + "' is not a number.");
                }

                values[index] = number;
            }

            return values;
        }

        // Element-wise operations need vectors of the SAME length
        private static void CheckSameLength(double[] vectorA, double[] vectorB)
        {
            if (vectorA.Length != vectorB.Length)
            {
                throw new ArgumentException("Vectors must have the same length. A has "
                    + vectorA.Length + " elements, B has " + vectorB.Length + " elements.");
            }
        }

        // Formula: result[i] = A[i] + B[i]
        public static double[] Add(double[] vectorA, double[] vectorB, out string steps)
        {
            CheckSameLength(vectorA, vectorB);
            double[] result = new double[vectorA.Length];
            string[] stepParts = new string[vectorA.Length];

            for (int index = 0; index < vectorA.Length; index++)
            {
                result[index] = vectorA[index] + vectorB[index];
                stepParts[index] = FormatNumber(vectorA[index]) + "+" + FormatNumber(vectorB[index]);
            }

            steps = "[" + string.Join(", ", stepParts) + "] = " + FormatVector(result);
            return result;
        }

        // Formula: result[i] = A[i] - B[i]
        public static double[] Subtract(double[] vectorA, double[] vectorB, out string steps)
        {
            CheckSameLength(vectorA, vectorB);
            double[] result = new double[vectorA.Length];
            string[] stepParts = new string[vectorA.Length];

            for (int index = 0; index < vectorA.Length; index++)
            {
                result[index] = vectorA[index] - vectorB[index];
                stepParts[index] = FormatNumber(vectorA[index]) + "-" + FormatNumber(vectorB[index]);
            }

            steps = "[" + string.Join(", ", stepParts) + "] = " + FormatVector(result);
            return result;
        }

        // Formula: result[i] = A[i] * B[i]
        public static double[] MultiplyElementWise(double[] vectorA, double[] vectorB, out string steps)
        {
            CheckSameLength(vectorA, vectorB);
            double[] result = new double[vectorA.Length];
            string[] stepParts = new string[vectorA.Length];

            for (int index = 0; index < vectorA.Length; index++)
            {
                result[index] = vectorA[index] * vectorB[index];
                stepParts[index] = FormatNumber(vectorA[index]) + "*" + FormatNumber(vectorB[index]);
            }

            steps = "[" + string.Join(", ", stepParts) + "] = " + FormatVector(result);
            return result;
        }

        // Formula: result[i] = A[i] / B[i]   (B[i] must not be 0)
        public static double[] DivideElementWise(double[] vectorA, double[] vectorB, out string steps)
        {
            CheckSameLength(vectorA, vectorB);
            double[] result = new double[vectorA.Length];
            string[] stepParts = new string[vectorA.Length];

            for (int index = 0; index < vectorA.Length; index++)
            {
                if (vectorB[index] == 0)
                {
                    throw new DivideByZeroException("Division by zero at position " + (index + 1) + ".");
                }

                result[index] = vectorA[index] / vectorB[index];
                stepParts[index] = FormatNumber(vectorA[index]) + "/" + FormatNumber(vectorB[index]);
            }

            steps = "[" + string.Join(", ", stepParts) + "] = " + FormatVector(result);
            return result;
        }

        // Nokta çarpım (Dot product): A · B = A[0]*B[0] + A[1]*B[1] + ... → ONE number (scalar)
        public static double DotProduct(double[] vectorA, double[] vectorB, out string steps)
        {
            CheckSameLength(vectorA, vectorB);
            double total = 0;
            string[] multiplicationParts = new string[vectorA.Length];
            string[] productParts = new string[vectorA.Length];

            for (int index = 0; index < vectorA.Length; index++)
            {
                double product = vectorA[index] * vectorB[index];
                total = total + product;
                multiplicationParts[index] = FormatNumber(vectorA[index]) + "*" + FormatNumber(vectorB[index]);
                productParts[index] = FormatNumber(product);
            }

            steps = string.Join(" + ", multiplicationParts) + " = "
                  + string.Join(" + ", productParts) + " = " + FormatNumber(total);
            return total;
        }

        // Shows a number without unnecessary zeros: 5 → "5", 0.25 → "0.25"
        public static string FormatNumber(double number)
        {
            return number.ToString("0.####", CultureInfo.InvariantCulture);
        }

        // Shows a vector like: [5, 7, 9]
        public static string FormatVector(double[] vector)
        {
            string[] parts = new string[vector.Length];
            for (int index = 0; index < vector.Length; index++)
            {
                parts[index] = FormatNumber(vector[index]);
            }
            return "[" + string.Join(", ", parts) + "]";
        }
    }
}