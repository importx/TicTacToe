using System;
using System.ComponentModel.Design;
using System.Security.Cryptography.X509Certificates;

public class CheckWinCondition
{
    public bool CheckWin(Player player, Player opponent, GameInfo gameInfo)
    {
        // Checks if the current player has met any of the winning conditions defined in the GameInfo class.
        // INPUT: Player object to check Tiles against winCon array in GameInfo class, added opponent   
        // OUTPUT: Returns true if the player has won, false otherwise.
        for (int row = 0; row < gameInfo.winCon.GetLength(0); row++)
        {
            if (player.Tiles.Contains(gameInfo.winCon[row, 0]) &&
                player.Tiles.Contains(gameInfo.winCon[row, 1]) &&
                player.Tiles.Contains(gameInfo.winCon[row, 2]))
            {
                Console.WriteLine($"{player.Name} wins!");
                player.Score["wins"]++;
                opponent.Score["losses"]++;
                return true;
            }
        }
        return false;
    }
}