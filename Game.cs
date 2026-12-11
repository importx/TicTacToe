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
    private static CheckWinCondition checkWinConditionPlayerOne = new CheckWinCondition(playerOne, gameInfo);
    private static CheckWinCondition checkWinConditionPlayerTwo = new CheckWinCondition(playerTwo, gameInfo);


    static void Main()
    {
        greetPlayer(gameInfo);
        requestRules(gameInfo);
        static List<string> gameTiles = gameInfo.validTileCoordinates;
        do
        { 
            gameBoard.DisplayBoard(playerOne, playerTwo);
            selectTile(playerOne, playerTwo); //TODO: Break this into selectTile() and checkWinCondition() methods
            
        } while (!checkWinConditionPlayerOne.CheckWin() && !checkWinConditionPlayerTwo.CheckWin() && validTileCoordinates.Count > 0);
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
            if (input.ToLower() == "y")
            {
                Console.WriteLine(gameInfo.GetRules());
            }
            else if (input.ToLower() == "n")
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
    static void checkContinuePlaying()
    {
        Console.WriteLine($"Player X Score: Wins - {playerOne.Score["wins"]}, Losses - {playerOne.Score["losses"]}, Ties - {playerOne.Score["ties"]}");
        Console.WriteLine($"Player O Score: Wins - {playerTwo.Score["wins"]}, Losses - {playerTwo.Score["losses"]}, Ties - {playerTwo.Score["ties"]}");
        Console.WriteLine("Do you want to play again? (y/n)");
        string input = Console.ReadLine();
        if (input.ToLower() == "y")
        {
            isPlaying = true;
            validTileCoordinates = new List<string> { "00", "01", "02", "10", "11", "12", "20", "21", "22" };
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
    static void selectTile(Player playerOne, Player playerTwo)
    {
        if (playerOne.Tiles.Count == playerTwo.Tiles.Count)
        {
            Console.WriteLine("Player X, it's your turn. Enter the coordinates of the tile you want to place your marker on:");
            string xMove = Console.ReadLine();
            if (validTileCoordinates.Contains(xMove))
            {
                validTileCoordinates.Remove(xMove);
            }
        }
        else
        {
            Console.WriteLine("Player O, it's your turn. Enter the coordinates of the tile you want to place your marker on:");
            string oMove = Console.ReadLine();
            if (validTileCoordinates.Contains(oMove))
            {
                validTileCoordinates.Remove(oMove);
                playerTwo.Tiles.Add(oMove);
            }
        }
    }
    // Starts the game loop and handles player turns
    static void playGame()
    {
        playerOne.Active = true;
        playerTwo.Active = false;
        while (isPlaying)
        {
            // Player X's turn
            if (playerOne.Active)
            {
                Console.WriteLine("Player X, it's your turn. Enter the coordinates of the tile you want to place your marker on:");
                string xMove = Console.ReadLine();
                if (validTileCoordinates.Contains(xMove))
                {
                    validTileCoordinates.Remove(xMove);
                    playerOne.Tiles.Add(xMove);
                    drawBoard();
                    if (checkWinCondition("X"))
                    {
                        Console.WriteLine("Player X wins!");
                        checkContinuePlaying();
                        break;
                    }

                    else if (validTileCoordinates.Count == 0)
                    {
                        Console.WriteLine("The game ends in a draw!");
                        playerOne.Score["ties"]++;
                        playerTwo.Score["ties"]++;
                        checkContinuePlaying();
                        break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid move. Please try again.");
                    drawBoard();
                    continue;
                }
            }
            playerOne.Active = false;
            playerTwo.Active = true;
            if (playerTwo.Active)
            {
                // Player O's turn
                Console.WriteLine("Player O, it's your turn. Enter the coordinates of the tile you want to place your marker on:");
                string oMove = Console.ReadLine();
                if (validTileCoordinates.Contains(oMove))
                {
                    validTileCoordinates.Remove(oMove);
                    playerTwo.Tiles.Add(oMove);
                    drawBoard();
                    if (checkWinCondition("O"))
                    {
                        Console.WriteLine("Player O wins!");
                        checkContinuePlaying();
                        break;
                    }
                    else if (validTileCoordinates.Count == 0)
                    {
                        Console.WriteLine("The game ends in a draw!");
                        playerOne.Score["ties"]++;
                        playerTwo.Score["ties"]++;
                        checkContinuePlaying();
                        break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid move. Please try again.");
                    drawBoard();
                    continue;
                }

            }
            playerOne.Active = true;
            playerTwo.Active = false;
            // Check for winning condition
            static bool checkWinCondition(string playerMarker)
            {
                if (playerMarker == "X")
                {
                    // Go through each winning combination
                    for (int win = 0; win < winCon.GetLength(0); win++)
                    {
                        bool allTilesFound = true;

                        // Check each tile in this winning combination
                        for (int tile = 0; tile < winCon.GetLength(1); tile++)
                        {
                            if (!playerOne.Tiles.Contains(winCon[win, tile]))
                            {
                                allTilesFound = false;
                                break;
                            }
                        }

                        // All three tiles were found
                        if (allTilesFound)
                        {
                            playerOne.Score["wins"]++;
                            playerTwo.Score["losses"]++;
                            return true;
                        }
                    }
                }
                else if (playerMarker == "O")
                {
                    // Go through each winning combination
                    for (int win = 0; win < winCon.GetLength(0); win++)
                    {
                        bool allTilesFound = true;

                        // Check each tile in this winning combination
                        for (int tile = 0; tile < winCon.GetLength(1); tile++)
                        {
                            if (!playerTwo.Tiles.Contains(winCon[win, tile]))
                            {
                                allTilesFound = false;
                                break;
                            }
                        }

                        // All three tiles were found
                        if (allTilesFound)
                        {
                            playerTwo.Score["wins"]++;
                            playerOne.Score["losses"]++;
                            return true;
                        }
                    }
                }
                return false;
            }
        }
    }
}
