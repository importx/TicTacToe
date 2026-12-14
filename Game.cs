using System;
using System.Collections.Generic;
/*
*	The game should be played by two players on at least a 3x3 grid.
*	    Drawn by drawBoard() method
*	Players should be able to place their respective marker of X or O on a given tile, taking turns making moves.
*	    Functionality handled by playGame() method
*	There should be clear instructions for how a player chooses a grid space for their marker.
*	    Instructions provided in greetPlayer() method
*	The game should maintain a scoreboard across multiple games.
*	    Displayed in checkContinuePlaying() method
*	The game’s board state should be displayed and updated after each player’s turn.
*	    Checked after each player’s turn in playGame() method
*	Winning conditions: The first player to get three of their symbols in a horizontal, vertical, or diagonal row should win the game. After the game ends, the game should prompt the players to either start a rematch or exit.
*	    Checked by checkWinCondition() method
*	Draw conditions: If all nine grid spaces are filled and no player achieves a winning condition, the game should end in a draw.
*	    Checked by checking if validTileCoordinates.Count == 0
 */
class Game
{
    private static GameInfo gameInfo = new GameInfo();  // GameInfo class instance to access game information and rules.
    private static DrawBoard gameBoard = new DrawBoard(gameInfo.BoardSize[0], gameInfo.BoardSize[1]); // DrawBoard class instance to handle drawing the game board.
    //private static bool isPlaying = true; // Flag to indicate if the game is still ongoing or if players want to continue playing after a game ends.
    private static Player playerOne = new Player("X"); // Player class instance for Player One with marker "X".
    private static Player playerTwo = new Player("O"); // Player class instance for Player Two with marker "O".
    private static CheckWinCondition winCheck = new CheckWinCondition(); // CheckWinCondition class instance to check for winning conditions.
    private static SelectTile selectTile = new SelectTile(); // SelectTile class instance to handle tile selection by players.
    static void Main()
    {
        playerOne.Name = "Player X";
        playerTwo.Name = "Player O";
        greetPlayer(gameInfo);
        requestRules(gameInfo);
        List<string> gameTiles = new List<string>(GameInfo.validTileCoordinates);
        
        do
        {
            gameBoard.DisplayBoard(playerOne, playerTwo); // Draw the game board.
            Player currentPlayer = playerOne.Tiles.Count <= playerTwo.Tiles.Count ? playerOne : playerTwo; // Determine the current player based on the number of tiles selected.
            selectTile.Select(currentPlayer, gameTiles); // Prompt the current player to select a tile.

        } while (!winCheck.CheckWin(playerOne, playerTwo, gameInfo) && !winCheck.CheckWin(playerTwo, playerOne, gameInfo) && gameTiles.Count > 0);
        // Check for draw conditions after the game loop ends.
        if (gameTiles.Count == 0 && !winCheck.CheckWin(playerOne, playerTwo, gameInfo) && !winCheck.CheckWin(playerTwo, playerOne, gameInfo))
        {
            Console.WriteLine("It's a draw!");
            playerOne.Score["ties"]++;
            playerTwo.Score["ties"]++;
        }

        checkContinuePlaying(gameTiles);
    }
    static void greetPlayer(GameInfo gameInfo)
    {// Display a greeting message to the player when the game starts.
        Console.WriteLine(gameInfo.GetGreeting());
    }
    static void requestRules(GameInfo gameInfo)
    {// Prompt the player to see if they want to view the rules of the game.
        Console.WriteLine("Would you like to see the rules of the game? (y/n)");
        string input = Console.ReadLine();
        try
        {
            if (input.Trim().ToLower() == "y" || input.Trim().ToLower() == "yes")
            {
                Console.WriteLine(gameInfo.GetRules());
            }
            else if (input.Trim().ToLower() == "n"  || input.Trim().ToLower() == "no")
            {
                Console.WriteLine("Let's start the game!");
            }
            else
            {
                throw new Exception("Invalid input. Please enter either 'Y', 'y','N', or 'n'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            requestRules(gameInfo);
        }
    }

    // Checks if players want to continue playing after a game ends.
    static void checkContinuePlaying(List<string> gameTiles)
    {
        Console.WriteLine($"Player X Score: Wins - {playerOne.Score["wins"]}, Losses - {playerOne.Score["losses"]}, Ties - {playerOne.Score["ties"]}");
        Console.WriteLine($"Player O Score: Wins - {playerTwo.Score["wins"]}, Losses - {playerTwo.Score["losses"]}, Ties - {playerTwo.Score["ties"]}");
        Console.WriteLine("Do you want to play again? (y/n)");
        string input = Console.ReadLine();
        if (input.Trim().ToLower() == "y" || input.Trim().ToLower() == "yes")
        {
            //isPlaying = true;
            gameTiles.Clear();
            gameTiles.AddRange(GameInfo.validTileCoordinates);
            playerOne.Tiles.Clear();
            playerTwo.Tiles.Clear();
            Main(); // Restart the game by calling Main() again.
        }
        else
        {
            //isPlaying = false;
            Console.WriteLine("Thanks for playing!");
        }
    }
}
