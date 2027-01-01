# C# Linear Algebra & Descriptive Statistics

A practical Windows Forms application for linear algebra and descriptive statistics operations. All core operations are written by hand without relying on any ready-made libraries, with a step-by-step explanation for every operation.

## Screenshots
![Vector and matrix operations with step-by-step solutions.](screenshots/linear-algebra.png)

Vector and matrix operations with step-by-step solutions.

![Population vs sample comparison with a histogram and an explanation of each statistic.](screenshots/descriptive-statistics.png)

Population vs sample comparison with a histogram and an explanation of each statistic.

## Features
### Linear Algebra
- Element-wise vector operations: addition, subtraction, multiplication and division.
- Vector dot product, which returns a single number.
- Element-wise matrix operations and matrix multiplication.
- Transpose, square check, identity and zero matrix, applied to A or B.
- Step-by-step explanation for every operation and clear error messages when size rules are broken.
### Descriptive Statistics
- Loads the students' exam scores file, with subject and group selection.
- Takes a random sample of any chosen size and compares it side by side with the population.
- Mean, median, mode, geometric mean and harmonic mean.
- Variance and standard deviation (divided by N for the population and by n−1 for the sample), and range.
- Skewness, kurtosis, quartiles and interquartile range (IQR).
- Distribution histogram with a mean line and a median line.
- A panel that explains each statistic's formula, calculation and interpretation when it is clicked.

## Tech Stack
C#, Windows Forms, .NET Framework 4.8, the built-in Chart control for graphs, and no external NuGet packages.

## Project Structure
- LinearAlgebra_DescriptiveStats/Calculations/ — vector and matrix operations.
- LinearAlgebra_DescriptiveStats/Data/ — CSV reading and the student record.
- LinearAlgebra_DescriptiveStats/Statistics/ — descriptive statistics calculations.
- LinearAlgebra_DescriptiveStats/Form1.cs — the interface and the link between buttons and calculations.
- LinearAlgebra_DescriptiveStats/StudentsPerformance.csv — the students' data.
- screenshots/ — screen images.

## Dataset
The data comes from the "Students Performance in Exams" dataset on Kaggle: https://www.kaggle.com/datasets/spscientist/students-performance-in-exams
