public static class SaddlePoints
{
    public static IEnumerable<(int, int)> Calculate(int[,] matrix)
    {
        List<(int, int)> goodTrees = new List<(int, int)>();
        List<int> largestRows = new List<int>();
        List<int> smallestColumns = new List<int>();
        
        for(int row = 0; row < matrix.GetLength(0); row++)
        {
            int largestInRow = int.MinValue;
            for(int column = 0; column < matrix.GetLength(1); column++)
            {
                if(matrix[row,column] > largestInRow) largestInRow = matrix[row, column];
            }
            if(largestInRow != int.MinValue) {
                largestRows.Add(largestInRow);
            }
        }

        for(int column = 0; column < matrix.GetLength(1); column++)
        {
            int smallestInColumn = int.MaxValue;
            for(int row = 0; row < matrix.GetLength(0); row++)
            {
                if(matrix[row,column] < smallestInColumn) smallestInColumn = matrix[row, column];
            }
            if(smallestInColumn != int.MaxValue) {
                smallestColumns.Add(smallestInColumn);
            }
        }

        for(int row = 0; row < matrix.GetLength(0); row++) {
            for(int column = 0; column < matrix.GetLength(1); column++) {
                if(matrix[row, column] == largestRows[row] && matrix[row, column] == smallestColumns[column]) {
                    goodTrees.Add((row + 1, column + 1));
                }
            }
        }

        return goodTrees;
    }
}
