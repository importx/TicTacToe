using System;

public class CheckWinCondition
{
    public bool CheckWin(Player player, GameInfo gameInfo)
    {
        // Checks if the current player has met any of the winning conditions defined in the GameInfo class.
        // INPUT: Player object to check Tiles against winCon array in GameInfo class.
        // OUTPUT: Returns true if the player has won, false otherwise.

        foreach (var winCondition in gameInfo.winCon)
        {
            for (int row = 0; row < gameInfo.winCon.GetLength(0); row++)
            {
                if (player.Tiles.Contains(winCondition[row, 0]) &&
                    player.Tiles.Contains(winCondition[row, 1]) &&
                    player.Tiles.Contains(winCondition[row, 2]))
                {
                    Console.WriteLine($"{player.Name} wins!");
                    player.Score["wins"]++;
                    return true;
                }
            }
        }
        return false;
    }
}


