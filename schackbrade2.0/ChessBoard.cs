namespace schackbrade
{
    internal class ChessBoard
    {
        private int size;

        public ChessBoard(int size)
        {
            this.size = size;
        }

        public void RenderBoard() 
        {
            for (int row = 0; row < size; row++) // ChatGPT suggested this set of code to render the chessboard
            {
                for (int col =0; col < size; col++)
                {
                    if ((row + col) % 2 == 0)
                        Console.Write("\u25FB "); // White square with space
                    else
                        Console.Write("\u25FC "); // Black square with space
                }
                Console.WriteLine();
            }
        }
    }
}
