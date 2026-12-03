using System;
using System.IO;

namespace TB.RPG_AGame
{
    internal class Program
    {
        //Map is 30x30
        static string[] rawMapData;
        //give the map the raw map data
        static char[,] map;
        static int mapHeight;
        static int mapWidth;
        //
        static char player = 'è';
        static char enemyU = 'Ü';
        //static char enemyO = 'Ö';
        //static char coin = '¢';

        static int playerX = 4;
        static int playerY = 9;

        //make enemies an array to have more then one?
        static int enemyUX = 5;
        static int enemyUY = 22;
        static int enemyMoveDirection;
        static int enemyXorYDirection;

        static void Main()
        {
            //read the map data
            rawMapData = File.ReadAllLines("Map.txt");

            //get the width and height from the raw map data
            mapHeight = rawMapData.Length;
            mapWidth = rawMapData[0].Length;

            //give map the width and height from raw map data
            map = new char[mapWidth, mapHeight];

            //Hide the blinking cursor
            Console.CursorVisible = false;
            
            //Game Setup
            ConvertMapData();
            
            //Start the game
            Console.WriteLine("A Text Based RPG");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Welcome to a Game!");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Please, Maximize the Window!");
            Console.WriteLine("");

            //set at the bottom of the console window
            Console.SetCursorPosition(0, 28);
            Console.WriteLine("Then, Hit any key to continue...");
            Console.ReadKey(true);
            Console.Clear();

            //game loop
            bool isGameRunning = true;
            while (isGameRunning)
            {
                //draw
                PrintMap();
                PrintPlayer();
                PrintEnemies();

                //update
                UpdatePlayer();
                UpdateEnemies();
                //UpdateMap();

                Console.SetCursorPosition(0, 33);
                Console.WriteLine("Enemy X: " + enemyUX);
                Console.WriteLine("Enemy Y: " + enemyUY);
                Console.WriteLine("X or Y: " + enemyXorYDirection);
                Console.WriteLine("Move Direction: " + enemyMoveDirection);

            }

            Console.WriteLine("\nGame Over!");
            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey(true);
        }

        static void PrintPlayer()
        {
            Console.SetCursorPosition(playerX, playerY);
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.BackgroundColor = ConsoleColor.White;

            Console.Write(player);
        }

        static void PrintEnemies()
        {
            Console.SetCursorPosition(enemyUX, enemyUY);
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.BackgroundColor = ConsoleColor.Gray;

            Console.Write(enemyU);
        }

        static void UpdateEnemies()
        {
            //randomly choose if the enemy will move in the x or y direction
            enemyXorYDirection = new Random().Next(1, 3);

            //randomly choose if the enemy will move in the positive or negative direction
            enemyMoveDirection = new Random().Next(1,3);

            //delta values for enemy movement
            int dX = 0;
            int dY = 0;

            //
            if (enemyXorYDirection == 1 && enemyMoveDirection == 1) dX = -1;
            if (enemyXorYDirection == 2 && enemyMoveDirection == 2) dX = +1;
            if (enemyXorYDirection == 1 && enemyMoveDirection == 1) dY = -1;
            if (enemyXorYDirection == 2 && enemyMoveDirection == 2) dY = +1;
            
            //
            char nextTile = map[enemyUX + dX, enemyUY + dY];

            //detect wall
            if (IsWall(nextTile)) return;

            //move enemy
            if (enemyXorYDirection == 1) enemyUX = enemyUX + dX;
            if(enemyXorYDirection == 2) enemyUY = enemyUY + dY;
            dX = 0;
            dY = 0;

            //range check

            //debugging Delta values
            Console.SetCursorPosition(35, 0);
            Console.WriteLine("dX : " + dX);
            Console.SetCursorPosition(35, 1);
            Console.WriteLine("dY :" + dY);
            //it works but he runs away off the map and crashes the game LOL
        }

        static void UpdatePlayer()
        {
            //read user input
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);

            while(Console.KeyAvailable) keyInfo = Console.ReadKey(true);

            //delta values for player movement
            int dY = 0;
            int dX = 0;

            //
            if (keyInfo.Key == ConsoleKey.S) dY = +1; 
            if (keyInfo.Key == ConsoleKey.W) dY = -1; 
            if (keyInfo.Key == ConsoleKey.A) dX = -1;
            if (keyInfo.Key == ConsoleKey.D) dX = +1;

            //
            char nextTile = map[playerX + dX, playerY + dY];

            //detect wall
            if (IsWall(nextTile)) return;

            //move player
            playerX = playerX + dX;
            playerY = playerY + dY;

            //range check

        }

        static bool IsWall(char tile)
        {
            if (tile == '≈') return true;
            if (tile == '~') return true;

            if (tile == '║') return true;
            if (tile == '═') return true;
            if (tile == '╝') return true;
            if (tile == '╗') return true;
            if (tile == '╚') return true;
            if (tile == '╔') return true;
            if (tile == '╨') return true;
            if (tile == '╥') return true;
            if (tile == '╡') return true;
            if (tile == '╞') return true;

            if (tile == 'Φ') return true;
            if (tile == '─') return true;
            if (tile == '#') return true;

            return false;
        }

        static void PrintRawMap()
        {
            Console.WriteLine("\n Display Raw Map Data");
            Console.WriteLine("");
            foreach (string row in rawMapData)
            {
                Console.WriteLine(row);
            }
        }

        static void ConvertMapData()
        {
            for (int row = 0; row < mapHeight; row++)
            {
                string currentRow = rawMapData[row];

                for(int col = 0; col < mapWidth; col++)
                {
                    char currentTile = currentRow[col];
                    map[col, row] = currentTile;
                }
            }
        }

        static void PrintMap()
        {
            for (int y = 0; y < mapHeight; y++)
            {
                for (int x = 0; x < mapWidth; x++)
                {
                    SetTileColour(map[x,y]);
                    Console.SetCursorPosition(x, y);
                    Console.Write(map[x, y]);
                }
                Console.WriteLine();
            }
            //Set the console colors back to default after printing the map
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.BackgroundColor = ConsoleColor.Black;
        }

        static void SetTileColour(Char tile)
        {
            switch (tile)
            {
                //Grass
                case '░':
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.BackgroundColor = ConsoleColor.Green;
                    break;
                //Grass Shadow
                case '▒':
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.BackgroundColor = ConsoleColor.DarkGreen;
                    break;
                //Flowers
                case '·':
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.BackgroundColor = ConsoleColor.Green;
                    break;
                //Indoor Floor
                case ' ':
                    Console.BackgroundColor = ConsoleColor.Yellow;
                    break;
                //Indoor Shadow Floor
                case '█':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    break;
                //Paths
                case '▓':
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.BackgroundColor = ConsoleColor.DarkYellow;
                    break;
                //Water
                case '≈':
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.BackgroundColor = ConsoleColor.DarkBlue;
                    break;
                case '~':
                    Console.ForegroundColor = ConsoleColor.DarkBlue;
                    Console.BackgroundColor = ConsoleColor.DarkBlue;
                    break;
                //house
                case '║':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                case '═':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                case '╝':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                case '╗':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                case '╚':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                case '╔':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                case '╨':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                case '╥':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                case '╡':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                case '╞':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                //Trees
                case 'Φ':
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.BackgroundColor = ConsoleColor.DarkGreen;
                    break;
                //doors
                case '─':
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.BackgroundColor = ConsoleColor.DarkYellow;
                    break;
                case '#':
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                //case '│':
                //    Console.ForegroundColor = ConsoleColor.Yellow;
                //    Console.BackgroundColor = ConsoleColor.DarkYellow;
                //    break;
                //case '¢':
                //    Console.ForegroundColor = ConsoleColor.DarkYellow;
                //    break;
            }
        }
    }
}