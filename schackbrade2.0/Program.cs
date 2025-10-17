namespace schackbrade
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.Unicode; // Chat GPT suggested this line to support Unicode characters
            
            int size = ReadSize();
            ChessBoard board = new ChessBoard(size);
            PieceManager pieceManager = new PieceManager();

            bool addingPieces = true;
            while (addingPieces)
            {
                // Render board before each new piece
                board.RenderBoard();

                // Ask user to pick a piece
                char piece = pieceManager.ReadPieceSymbol();

                // Ask user for placement location
                var (row, col) = pieceManager.ReadPiecePosition(size);

                // Place piece on board
                board.PlacePiece(piece, row, col);

                // Render updated board
                board.RenderBoard();

                // Ask if user wants to add another piece
                Console.Write("Do you want to add another piece? (y/n): ");
                if (Console.ReadLine().ToLower() != "y")
                    break;
            }
        }
        

        static int ReadSize()
        {
            Console.Write("Enter the size of the chessboard (3 - 50): ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out int size) && size >= 3 && size <= 50)
            {
                return size;
            }
            else
            {
                Console.WriteLine("Invalid size. Please enter number within range.");
                return ReadSize();
            }
        }
    }
}
