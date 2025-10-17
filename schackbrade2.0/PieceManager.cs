namespace schackbrade
{
    internal class PieceManager
    {
        // Method to display menu and read choice
        public char ReadPieceSymbol()
        {
            Console.WriteLine("Choose a piece to place:");
            Console.WriteLine("1. ♔ White King");
            Console.WriteLine("2. ♕ White Queen");
            Console.WriteLine("3. ♖ White Rook");
            Console.WriteLine("4. ♗ White Bishop");
            Console.WriteLine("5. ♘ White Knight");
            Console.WriteLine("6. ♙ White Pawn");
            Console.WriteLine("7. ♚ Black King");
            Console.WriteLine("8. ♛ Black Queen");
            Console.WriteLine("9. ♜ Black Rook");
            Console.WriteLine("10. ♝ Black Bishop");
            Console.WriteLine("11. ♞ Black Knight");
            Console.WriteLine("12. ♟ Black Pawn");

            Console.Write("Enter your choice (1–12): ");
            string choice = Console.ReadLine();

            return choice switch
            {
                "1" => '♔',
                "2" => '♕',
                "3" => '♖',
                "4" => '♗',
                "5" => '♘',
                "6" => '♙',
                "7" => '♚',
                "8" => '♛',
                "9" => '♜',
                "10" => '♝',
                "11" => '♞',
                "12" => '♟',
                _ => 'X' // fallback symbol
            };
        }
        // Method to read piece position
        public (int row, int col) ReadPiecePosition(int boardSize)
        {
            while (true)
            {
                Console.Write("Enter position to place your piece (e.g., E7): ");
                string input = Console.ReadLine().ToUpper();

                if (input.Length >= 2)
                {
                    char colChar = input[0];
                    string rowPart = input.Substring(1);

                    int colIndex = colChar - 'A'; // A -> 0, B -> 1, etc.

                    if (int.TryParse(rowPart, out int rowNumber))
                    {
                        int rowIndex = rowNumber - 1;

                        if (colIndex >= 0 && colIndex < boardSize && rowIndex >= 0 && rowIndex < boardSize)
                        {
                            return (rowIndex, colIndex);
                        }
                    }
                }
                Console.WriteLine("Invalid position. Please choose again.");
            }
        }
    }
}
