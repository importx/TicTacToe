using System;

//GameInfo class is responsible for storing and providing information about the game, such as its name, description, and rules.
public class GameInfo
{
    public string GameName { get; } = "Tic Tac Toe";
    public string GameDescription { get; } = "A simple strategy game for two players.";
    public string GameRules { get; } = "The game is played on a 3x3 grid.\n" +
            "Players take turns placing their marker (X or O) on the grid.\n" +
            "The first player to get three of their markers in a row (horizontally, vertically, or diagonally) wins!\n" +
            "If all nine spaces are filled and no player has won, the game ends in a draw.\n" +
            "To make a move, enter the coordinates of the tile you want to place your marker on (e.g., '00' for the top-left corner).\n" +
            "Let's start the game!";
    public List<int> BoardSize { get; } = new List<int> { 3, 3 }; // Default board size is 3x3}

    public string GetGreeting()
    {
        return $"Welcome to {GameName}!";
    }
    public string GetRules()
    {  
        return GameRules;
    }

    public static List<string> validTileCoordinates { get; } = new () { "00", "01", "02", "10", "11", "12", "20", "21", "22" };
    public string[,] winCon = new string[8, 3]
    {
        { "00", "01", "02" },
        { "10", "11", "12" },
        { "20", "21", "22" },
        { "00", "10", "20" },
        { "01", "11", "21" },
        { "02", "12", "22" },
        { "00", "11", "22" },
        { "02", "11", "20" }

    };
}
