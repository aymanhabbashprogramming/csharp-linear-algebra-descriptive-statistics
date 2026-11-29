using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace LinearAlgebra_DescriptiveStats.Data
{
    public static class CsvLoader
    {
        public static List<StudentRecord> Load()
        {
            string filePath = Path.Combine(Application.StartupPath, "StudentsPerformance.csv");
            var records = new List<StudentRecord>();

            string[] lines = File.ReadAllLines(filePath);

            // first line is the header — skip it
            for (int lineIndex = 1; lineIndex < lines.Length; lineIndex++)
            {
                string line = lines[lineIndex].Trim();
                if (string.IsNullOrEmpty(line)) continue;

                string[] fields = SplitCsvLine(line);
                if (fields.Length < 8) continue;

                var record = new StudentRecord
                {
                    Gender            = StripQuotes(fields[0]),
                    RaceEthnicity     = StripQuotes(fields[1]),
                    ParentalEducation = StripQuotes(fields[2]),
                    Lunch             = StripQuotes(fields[3]),
                    TestPreparation   = StripQuotes(fields[4]),
                    MathScore    = double.Parse(StripQuotes(fields[5]), CultureInfo.InvariantCulture),
                    ReadingScore = double.Parse(StripQuotes(fields[6]), CultureInfo.InvariantCulture),
                    WritingScore = double.Parse(StripQuotes(fields[7]), CultureInfo.InvariantCulture),
                };
                records.Add(record);
            }

            return records;
        }

        private static string StripQuotes(string field)
        {
            field = field.Trim();
            if (field.Length >= 2 && field[0] == '"' && field[field.Length - 1] == '"')
                return field.Substring(1, field.Length - 2);
            return field;
        }

        // Splits a CSV line respecting double-quoted fields
        private static string[] SplitCsvLine(string line)
        {
            var fields = new List<string>();
            bool insideQuotes = false;
            int fieldStart = 0;

            for (int charIndex = 0; charIndex < line.Length; charIndex++)
            {
                char character = line[charIndex];
                if (character == '"')
                {
                    insideQuotes = !insideQuotes;
                }
                else if (character == ',' && !insideQuotes)
                {
                    fields.Add(line.Substring(fieldStart, charIndex - fieldStart));
                    fieldStart = charIndex + 1;
                }
            }
            fields.Add(line.Substring(fieldStart));
            return fields.ToArray();
        }
    }
}
