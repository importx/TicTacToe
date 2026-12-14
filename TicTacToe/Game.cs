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
    private static GameInfo gameInfo = new GameInfo();
    private static DrawBoard gameBoard = new DrawBoard(gameInfo.BoardSize[0], gameInfo.BoardSize[1]);
    private static bool isPlaying = true;
    private static Player playerOne = new Player("X");
    private static Player playerTwo = new Player("O");
    private static CheckWinCondition winCheck = new CheckWinCondition();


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
            selectTile(playerOne, playerTwo, gameTiles); // Players select tiles and check for winning conditions or a draw.

        } while (!winCheck.CheckWin(playerOne, gameInfo) && !winCheck.CheckWin(playerTwo, gameInfo) && gameTiles.Count > 0);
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
            if (input.Trim().ToLower() == "y")
            {
                Console.WriteLine(gameInfo.GetRules());
            }
            else if (input.Trim().ToLower() == "n")
            {
                Console.WriteLine("Let's start the game!");
            }
            else
            {
                throw new Exception("Invalid input. Please enter 'y' or 'n'.");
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
        if (input.Trim().ToLower() == "y")
        {
            isPlaying = true;
            gameTiles.Clear();
            gameTiles.AddRange(GameInfo.validTileCoordinates);
            playerOne.Tiles.Clear();
            playerTwo.Tiles.Clear();
        }
        else
        {
            isPlaying = false;
            Console.WriteLine("Thanks for playing!");
        }
    }
    // Selects a tile for the current player and checks for winning conditions or a draw.
    static void selectTile(Player playerOne, Player playerTwo, List<string> gameTiles)
    { // INPUT: Player objects to check Tile Count against the other player's Tile Count to determine turn order.
        // OUTPUT: Returns true if the player has won, false otherwise.
        Player currentPlayer = playerOne.Tiles.Count <= playerTwo.Tiles.Count ? playerOne : playerTwo;
        Console.WriteLine($"{currentPlayer.Name}'s turn. Please select a tile (e.g., '00' for the top-left corner):");
        string input = Console.ReadLine();
        try
        {
            if (!gameTiles.Contains(input))
            {
                throw new Exception("Invalid tile coordinate. Please enter a valid coordinate." + "\nCurrent valid coordinates: " + string.Join(", ", gameTiles));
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
