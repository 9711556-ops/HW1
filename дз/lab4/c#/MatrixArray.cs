using System;

class MatrixArray
{
    private int[,] array;

    private double arverageValue;

    // Конструктор для створення масиву
    public MatrixArray(int[,] array)
    {
        this.array = array;
        CalculateAverage();
    }

    // Метод для обчислення середнього значення під час ініціалізації
    private void CalculateAverage()
    {
        if (array.Length == 0)
        {
            arverageValue = 0;
            return;
        }

        double sum = 0;
        foreach (int element in array)
        {
            sum += element;
        }
        arverageValue = sum / array.Length;
    }

    public double Average
    {
        get { return arverageValue; }
    }

    // Одновимірний ідексатор, що повертає добуток усіх елементів заданого стовпця
    public long this[int columnIndex]
    {
        get
        {
            int rowsCount = array.GetLength(0);
            int colsCount = array.GetLength(1);

            if (columnIndex < 0 || columnIndex >= colsCount)
            {
                throw new IndexOutOfRangeException("Індекс стовпця виходить за межі");
            }

            long product = 1;
            for (int i = 0; i < rowsCount; i++)
            {
                product *= array[i, columnIndex];
            }
            return product;
        }
    }

    public void PrintMatrix()
    {
        int rows = array.GetLength(0);
        int cols = array.GetLength(1);

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{array[i, j],4}");
            }
            Console.WriteLine();
        }
    }
}
