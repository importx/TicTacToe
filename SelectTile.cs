using System;

public class SelectTile

    static string CleanInput(string input)
    {
        return string.Concat(input
            .Where(c => !char.IsWhiteSpace(c) && c != ','));
    }
    
	public void SelectTile(Player playerOne, Player playerTwo, List<string> gameTiles)
	{
        /*
        * INPUT: Player objects to check Tile Count against the other player's Tile Count to determine turn order.
        * OUTPUT: Returns true if the player has won, false otherwise.
        * Method shall validate input and accept only valid tile coordinates from the gameTiles list.
        * If the input is invalid, an exception will be thrown and the player will be prompted to enter a valid coordinate.
        */
        Player currentPlayer = playerOne.Tiles.Count <= playerTwo.Tiles.Count ? playerOne : playerTwo;
        Console.WriteLine($"{currentPlayer.Name}'s turn. Please select a tile (e.g., '00' for the top-left corner):");
        string input = Console.ReadLine() ?? ""

        input = CleanInput(input); // Remove any whitespace or commas from the input string.

        try
        {
            if (!gameTiles.Contains(input))
            {
                throw new Exception("Invalid tile coordinate. You submitted: " + input + ". \nPlease enter a valid coordinate." + "\nCurrent valid coordinates: " + string.Join(", ", gameTiles));
            }
            else
            {
                currentPlayer.AddTile(input);
                gameTiles.Remove(input);
                gameBoard.DisplayBoard(playerOne, playerTwo);
                if (winCheck.CheckWin(currentPlayer, gameInfo))
                {
                    currentPlayer.Score["wins"]++;
                    Player otherPlayer = currentPlayer == playerOne ? playerTwo : playerOne;
                    otherPlayer.Score["losses"]++;
                    checkContinuePlaying(gameTiles);
                }
                else if (gameTiles.Count == 0)
                {
                    Console.WriteLine("It's a draw!");
                    playerOne.Score["ties"]++;
                    playerTwo.Score["ties"]++;
                    checkContinuePlaying(gameTiles);
                }
                else
                {
                    selectTile(playerOne, playerTwo, gameTiles);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            selectTile(playerOne, playerTwo, gameTiles);
        }

    }
}
