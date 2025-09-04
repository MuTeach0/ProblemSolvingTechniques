const int SIZE = 9;

int[,] board = {
    {5, 3, 0, 0, 7, 0, 0, 0, 0},
    {6, 0, 0, 1, 9, 5, 0, 0, 0},
    {0, 9, 8, 0, 0, 0, 0, 6, 0},
    {8, 0, 0, 0, 6, 0, 0, 0, 3},
    {4, 0, 0, 8, 0, 3, 0, 0, 1},
    {7, 0, 0, 0, 2, 0, 0, 0, 6},
    {0, 6, 0, 0, 0, 0, 2, 8, 0},
    {0, 0, 0, 4, 1, 9, 0, 0, 5},
    {0, 0, 0, 0, 8, 0, 0, 7, 9},
};

Console.WriteLine("Before");
PrintBoard(board);
Console.WriteLine();
Console.WriteLine("After");
SolveSudoku(board);
PrintBoard(board);

void PrintBoard(int[,] board)
{
  for (int row = 0; row < SIZE; row++)
  {
    if (row % 3 == 0 && row != 0)
      Console.WriteLine("-----------------------");
    for (int col = 0; col < SIZE; col++)
    {
      if (col % 3 == 0 && col != 0)
        Console.Write(" |");
      Console.Write(board[row, col] == 0 ? " ■" : $" {board[row, col]}");
    }
    Console.WriteLine();
  }
}

bool SolveSudoku(int[,] board)
{
  for (int row = 0; row < SIZE; row++)
    for (int col = 0; col < SIZE; col++)
      if (board[row, col] == 0)
      {
        for (int num = 1; num <= SIZE; num++)
          if (IsValid(board, row, col, num))
          {
            board[row, col] = num; // Try
            if (SolveSudoku(board))
              return true;
            board[row, col] = 0; // backtrack
          }
        return false;
      }
  return true;
}

bool IsValid(int[,] board, int row, int col, int num)
{
  int boxRowStart = row - row % 3;
  int boxColStart = col - col % 3;
  for (int i = 0; i < SIZE; i++)

    if
    (
        board[row, i] == num || // Check if num exists in row
        board[i, col] == num || // Check if num exists in col
        board[boxRowStart + i / 3, boxColStart + i % 3] == num // Check if num exists in 3x3 grid (box)
    )
      return false;

  return true;
}