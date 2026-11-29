using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace LinearAlgebra_DescriptiveStats.Statistics
{
    public static class DescriptiveStatistics
    {
        // ── Mean ────────────────────────────────────────────────────────────────
        // Mean = (x₁ + x₂ + ... + xN) / N
        public static double Mean(double[] values)
        {
            int numberOfValues = values.Length;
            double sum = 0.0;
            for (int i = 0; i < numberOfValues; i++)
                sum += values[i];
            return sum / numberOfValues;
        }

        // ── Median ───────────────────────────────────────────────────────────────
        // Sort values; N odd → middle element; N even → average of the two middle elements
        public static double Median(double[] values)
        {
            double[] sorted = SortedCopy(values);
            int numberOfValues = sorted.Length;
            if (numberOfValues % 2 == 1)
                return sorted[numberOfValues / 2];
            else
                return (sorted[numberOfValues / 2 - 1] + sorted[numberOfValues / 2]) / 2.0;
        }

        // ── Modes ────────────────────────────────────────────────────────────────
        // Returns all values that appear most often; "no mode" when every value appears exactly once
        public static string Modes(double[] values)
        {
            var frequencyMap = new Dictionary<double, int>();
            for (int i = 0; i < values.Length; i++)
            {
                if (frequencyMap.ContainsKey(values[i]))
                    frequencyMap[values[i]] += 1;
                else
                    frequencyMap[values[i]] = 1;
            }

            int maximumFrequency = 0;
            foreach (var pair in frequencyMap)
            {
                if (pair.Value > maximumFrequency)
                    maximumFrequency = pair.Value;
            }

            if (maximumFrequency <= 1)
                return "no mode";

            var modeValues = new List<double>();
            foreach (var pair in frequencyMap)
            {
                if (pair.Value == maximumFrequency)
                    modeValues.Add(pair.Key);
            }
            modeValues.Sort();

            var sb = new StringBuilder();
            for (int i = 0; i < modeValues.Count; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(modeValues[i].ToString("F2", CultureInfo.InvariantCulture));
            }
            return sb.ToString();
        }

        // ── Geometric Mean ───────────────────────────────────────────────────────
        // GeometricMean = exp(Σ ln(xᵢ) / N)  — equivalent to (x₁ × x₂ × ... × xN)^(1/N)
        // Values ≤ 0 are skipped; skippedCount reports how many were excluded
        public static double GeometricMean(double[] values, out int skippedCount)
        {
            skippedCount = 0;
            double logSum  = 0.0;
            int    validCount = 0;

            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] <= 0.0)
                {
                    skippedCount++;
                    continue;
                }
                logSum += Math.Log(values[i]);
                validCount++;
            }

            if (validCount == 0) return double.NaN;
            return Math.Exp(logSum / validCount);
        }

        // ── Harmonic Mean ────────────────────────────────────────────────────────
        // HarmonicMean = N / (1/x₁ + 1/x₂ + ... + 1/xN)
        // Values = 0 are skipped; skippedCount reports how many were excluded
        public static double HarmonicMean(double[] values, out int skippedCount)
        {
            skippedCount  = 0;
            double reciprocalSum = 0.0;
            int    validCount    = 0;

            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] == 0.0)
                {
                    skippedCount++;
                    continue;
                }
                reciprocalSum += 1.0 / values[i];
                validCount++;
            }

            if (validCount == 0) return double.NaN;
            return validCount / reciprocalSum;
        }

        // ── Population Variance (÷N) ─────────────────────────────────────────────
        // σ² = Σ(xᵢ − μ)² / N
        public static double PopulationVariance(double[] values)
        {
            double mean = Mean(values);
            int    numberOfValues = values.Length;
            double sumOfSquaredDeviations = 0.0;
            for (int i = 0; i < numberOfValues; i++)
            {
                double deviation = values[i] - mean;
                sumOfSquaredDeviations += deviation * deviation;
            }
            return sumOfSquaredDeviations / numberOfValues;
        }

        // ── Sample Variance (÷(n−1)) ─────────────────────────────────────────────
        // s² = Σ(xᵢ − x̄)² / (n−1)   — Bessel's correction for unbiased estimation
        public static double SampleVariance(double[] values)
        {
            int numberOfValues = values.Length;
            if (numberOfValues < 2) return double.NaN;

            double mean = Mean(values);
            double sumOfSquaredDeviations = 0.0;
            for (int i = 0; i < numberOfValues; i++)
            {
                double deviation = values[i] - mean;
                sumOfSquaredDeviations += deviation * deviation;
            }
            return sumOfSquaredDeviations / (numberOfValues - 1);
        }

        // ── Population Standard Deviation ────────────────────────────────────────
        // σ = √(σ²)
        public static double PopulationStdDev(double[] values)
        {
            return Math.Sqrt(PopulationVariance(values));
        }

        // ── Sample Standard Deviation ────────────────────────────────────────────
        // s = √(s²)
        public static double SampleStdDev(double[] values)
        {
            return Math.Sqrt(SampleVariance(values));
        }

        // ── Min ──────────────────────────────────────────────────────────────────
        public static double Min(double[] values)
        {
            double minimum = values[0];
            for (int i = 1; i < values.Length; i++)
                if (values[i] < minimum) minimum = values[i];
            return minimum;
        }

        // ── Max ──────────────────────────────────────────────────────────────────
        public static double Max(double[] values)
        {
            double maximum = values[0];
            for (int i = 1; i < values.Length; i++)
                if (values[i] > maximum) maximum = values[i];
            return maximum;
        }

        // ── Range ────────────────────────────────────────────────────────────────
        // Range = Max − Min
        public static double Range(double[] values)
        {
            return Max(values) - Min(values);
        }

        // ── Percentile (linear interpolation — matches numpy/pandas default) ──────
        // continuousIndex = (p / 100) × (n − 1); result = lower + fraction × (upper − lower)
        public static double Percentile(double[] values, double percentile)
        {
            double[] sorted = SortedCopy(values);
            int numberOfValues = sorted.Length;

            if (numberOfValues == 1) return sorted[0];

            double continuousIndex = (percentile / 100.0) * (numberOfValues - 1);
            int    lowerIndex      = (int)Math.Floor(continuousIndex);
            int    upperIndex      = (int)Math.Ceiling(continuousIndex);
            double fraction        = continuousIndex - lowerIndex;

            return sorted[lowerIndex] + fraction * (sorted[upperIndex] - sorted[lowerIndex]);
        }

        // ── Q1, Q2, Q3 ──────────────────────────────────────────────────────────
        public static double Q1(double[] values) { return Percentile(values, 25.0); }
        public static double Q2(double[] values) { return Percentile(values, 50.0); }
        public static double Q3(double[] values) { return Percentile(values, 75.0); }

        // ── IQR ─────────────────────────────────────────────────────────────────
        // IQR = Q3 − Q1
        public static double IQR(double[] values)
        {
            return Q3(values) - Q1(values);
        }

        // ── Skewness (pandas .skew() — adjusted Fisher-Pearson, bias-corrected) ──
        // G₁ = [n / ((n−1)(n−2))] × Σ[(xᵢ − x̄) / s]³   where s = sample std dev
        public static double Skewness(double[] values)
        {
            int numberOfValues = values.Length;
            if (numberOfValues < 3) return double.NaN;

            double mean           = Mean(values);
            double sampleStdDev   = SampleStdDev(values);
            if (sampleStdDev == 0.0) return 0.0;

            double cubedDeviationSum = 0.0;
            for (int i = 0; i < numberOfValues; i++)
            {
                double standardisedDeviation = (values[i] - mean) / sampleStdDev;
                cubedDeviationSum += standardisedDeviation * standardisedDeviation * standardisedDeviation;
            }

            double adjustmentFactor = (double)numberOfValues
                                    / ((double)(numberOfValues - 1) * (double)(numberOfValues - 2));
            return adjustmentFactor * cubedDeviationSum;
        }

        // ── Kurtosis (pandas .kurt() — bias-corrected, excess kurtosis: normal = 0) ─
        // K = [(n(n+1)) / ((n−1)(n−2)(n−3))] × Σ[(xᵢ−x̄)/s]⁴  −  [3(n−1)²] / [(n−2)(n−3)]
        public static double Kurtosis(double[] values)
        {
            int numberOfValues = values.Length;
            if (numberOfValues < 4) return double.NaN;

            double mean         = Mean(values);
            double sampleStdDev = SampleStdDev(values);
            if (sampleStdDev == 0.0) return double.NaN;

            double fourthPowerSum = 0.0;
            for (int i = 0; i < numberOfValues; i++)
            {
                double standardisedDeviation = (values[i] - mean) / sampleStdDev;
                double squared = standardisedDeviation * standardisedDeviation;
                fourthPowerSum += squared * squared;
            }

            double n          = numberOfValues;
            double firstTerm  = (n * (n + 1)) / ((n - 1) * (n - 2) * (n - 3)) * fourthPowerSum;
            double secondTerm = (3.0 * (n - 1) * (n - 1)) / ((n - 2) * (n - 3));
            return firstTerm - secondTerm;
        }

        // ── Pearson Skewness ─────────────────────────────────────────────────────
        // PearsonSkewness = 3 × (Mean − Median) / StdDev   (uses sample std dev)
        public static double PearsonSkewness(double[] values)
        {
            double mean    = Mean(values);
            double median  = Median(values);
            double stdDev  = SampleStdDev(values);
            if (double.IsNaN(stdDev) || stdDev == 0.0) return 0.0;
            return 3.0 * (mean - median) / stdDev;
        }

        // ── Helper: returns a sorted copy without modifying the original ──────────
        private static double[] SortedCopy(double[] values)
        {
            double[] sorted = new double[values.Length];
            Array.Copy(values, sorted, values.Length);
            Array.Sort(sorted);
            return sorted;
        }
    }
}
