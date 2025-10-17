namespace schackbrade
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.Unicode; // Chat GPT suggested this line to support Unicode characters
            int size = ReadSize();
            ChessBoard board = new ChessBoard(size);
            board.RenderBoard();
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
