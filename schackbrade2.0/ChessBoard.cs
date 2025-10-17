namespace schackbrade
{
    internal class ChessBoard
    {
        private int size;

        // Fields to store one piece and its position
        //private char? pieceSymbol = null;
        //private int pieceRow = -1;
        //private int pieceCol = -1;
        //private List<(char symbol, int row, int col)> pieces = new();
        private Dictionary<(int row, int col), char> pieces = new();

        public ChessBoard(int size)
        {
            this.size = size;
        }

        public void RenderBoard()
        {
            Console.Clear();
            // Print column headers
            Console.Write("   ");
            for (int col = 0; col < size; col++)
                Console.Write(GetColumnLetter(col) + " ");
            Console.WriteLine();

            for (int row = 0; row < size; row++)
            {
                Console.Write($"{row + 1,2} "); // Row header

                for (int col = 0; col < size; col++)
                {
                    //if (row == pieceRow && col == pieceCol && pieceSymbol.HasValue)
                    //{
                    //    Console.Write(pieceSymbol.Value + " "); // Print piece
                    //}
                    //var piece = pieces.FirstOrDefault(p => p.row == row && p.col == col);
                    //if (piece != default)
                    //{
                    //    Console.Write(piece.symbol + " "); // Print piece
                    //}
                    if (pieces.TryGetValue((row, col), out char piece))
                    {
                        Console.Write(piece + " ");
                    }
                    else if ((row + col) % 2 == 0)
                    {
                        Console.Write("\u25FB "); // White square
                    }
                    else
                    {
                        Console.Write("\u25FC "); // Black square
                    }
                }

                Console.WriteLine();
            }
        }
        
        private string GetColumnLetter(int colIndex)
        {
            string result = "";
            while (colIndex >= 0)
            {
                result = (char)('A' + (colIndex % 26)) + result;
                colIndex = colIndex / 26 - 1;
            }
            return result;
        }

        public void PlacePiece(char symbol, int row, int col)
        {
            pieces[(row, col)] = symbol;
            //pieceSymbol = symbol;
            //pieceRow = row;
            //pieceCol = col;
            // Remove any existing piece at the position
            //pieces.RemoveAll(p => p.row == row && p.col == col);
            // Add new piece
            //pieces.Add((symbol, row, col));
        }
    }
}
