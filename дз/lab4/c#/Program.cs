using System;

int[,] testMatrix =
{
    { 2, 4, 1 },
    { 3, 5, 2 },
    { 1, 2, 4 },
};

MatrixArray matrix = new MatrixArray(testMatrix);

Console.WriteLine("Початковий масив:");
matrix.PrintMatrix();
Console.WriteLine("\n\n");

Console.WriteLine($"Середнє значення всіх елементів масиву: {matrix.Average:F5}");
Console.WriteLine("\n\n");

int columnsCount = testMatrix.GetLength(1);
for (int col = 0; col < columnsCount; col++)
{
    Console.WriteLine($"Добуток елементів у стовпці з індексом {col}: {matrix[col]}");
}