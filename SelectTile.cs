using System;

public class SelectTile {
    /*
    * INPUT: Player objects to check Tile Count against the other player's Tile Count to determine turn order.
    * OUTPUT: Returns true if the player has won, false otherwise.
    * Method shall validate input and accept only valid tile coordinates from the gameTiles list.
    * If the input is invalid, an exception will be thrown and the player will be prompted to enter a valid coordinate.
    */

    static string CleanInput(string input)
    {
        // INPUT: String
        // OUTPUT: String
        // Removes white spaces and commas
        return string.Concat(input
            .Where(c => !char.IsWhiteSpace(c) && c != ','));
    }

    public void Select(Player player, List<string> gameTiles)
	{
        /*
         * INPUT: Player class object and a List of available tiles to pick from
         * OUTPUT: The selected tile coordinate.
         * Modifies the available tiles so that duplicate selection is not allowed.
         */
        // Handled by the Game class, which will call this method and pass in the current player and the list of available tiles.
        //Player currentPlayer = playerOne.Tiles.Count <= playerTwo.Tiles.Count ? playerOne : playerTwo;
        Console.WriteLine($"{player.Name}'s turn. Please select a tile (e.g., '00' for the top-left corner):");
        string input = Console.ReadLine() ?? ""; // FIXED: Added semi-colon to the end of the line to terminate the statement correctly.

        input = CleanInput(input); // Remove any whitespace or commas from the input string.

        try
        {
            if (!gameTiles.Contains(input))
            {
                throw new Exception("Invalid tile coordinate. You submitted: " + input + ". \nPlease enter a valid coordinate." + "\nCurrent valid coordinates: " + string.Join(", ", gameTiles));
            }
            else
            {
                player.AddTile(input);
                gameTiles.Remove(input);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            Select(player, gameTiles);
        }
    }
}   