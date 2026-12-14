using System;

public class DrawBoard
{// Responsible for drawing the game board and displaying the current state of the game.
    private int Rows { get; set; }
    private int Columns { get; set; }


    public DrawBoard(int rows, int columns)
    {
        Rows = rows;
        Columns = columns; 
    }

    public void DisplayBoard(Player playerOne, Player playerTwo)
    {// Draws the game board and displays the current state of the game
        Console.WriteLine("Current Board State:");
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Columns; j++)
            {
                {
                    DrawTile(i, j, playerOne, playerTwo);
                }
            }
            Console.WriteLine(); // Move to the next line after each row is drawn.
        }
        Console.WriteLine(); // Add a new line after the board is displayed.
    }

    private void DrawTile(int row, int column, Player playerOne, Player playerTwo)
    {// Assigns the appropriate marker (X or O) to each tile based on the players' moves and displays the current state of the game board.
        string tile = $"{row}{column}";

        if (playerOne.Tiles.Contains(tile))
        {
            Console.Write("[X]");
        }
        else if (playerTwo.Tiles.Contains(tile))
        {
            Console.Write("[O]");
        }
        else
        {
            Console.Write("[ ]");
        }
    }
}