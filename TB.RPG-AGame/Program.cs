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
        static char enemyO = 'Ö';
        static char coin = '¢';

        static int playerX = 4, playerY = 9;
        static int enemyUX = 5, enemyUY = 22;
        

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
            
            Console.WriteLine("A Text Based RPG");
            Console.ReadKey();
            Console.WriteLine("\nWelcome to a Game!");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("Maximize the Window!");
            Console.WriteLine("");
            Console.SetCursorPosition(0, 27);
            Console.WriteLine("\nHit any key to continue...");
            Console.ReadKey(true);
            Console.Clear();

            //Game Setup
            ConvertMapData();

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
                //UpdateMap();
                //UpdateEnemies();
            }




            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey(true);
        }

        static void PrintPlayer()
        {
            Console.SetCursorPosition(playerX, playerY);
            Console.Write(player);
        }

        static void PrintEnemies()
        {

            //Print Enemy U
            Console.SetCursorPosition(enemyUX, enemyUY); // detection range 2 tiles
            Console.Write(enemyU);
            //Print Enemy O
            //Console.SetCursorPosition(15, 15);
            //Console.Write(enemyO);
        }

        static void UpdateMap()
        {

        }

        static void UpdatePlayer()
        {
            //read user input
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);

            while(Console.KeyAvailable) keyInfo = Console.ReadKey(true);

            int dY = 0;
            int dX = 0;
            //
            if (keyInfo.Key == ConsoleKey.S) 
            { 
                dY = + 1; 
            }

            if (keyInfo.Key == ConsoleKey.W)
            { 
                dY =  - 1; 
            }

            if (keyInfo.Key == ConsoleKey.A) { dX = -1; }

            if (keyInfo.Key == ConsoleKey.D) { dX = +1; }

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
            //
            switch (tile)
            {
                #region Walkables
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
                #endregion

                #region Collisions
                //Water
                case '≈':
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.BackgroundColor = ConsoleColor.DarkBlue;
                    break;
                case '~':
                    Console.ForegroundColor = ConsoleColor.DarkBlue;
                    Console.BackgroundColor = ConsoleColor.DarkBlue;
                    break;

                //House Parts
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
                #endregion

                #region Unlockables
                case '─':
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.BackgroundColor = ConsoleColor.DarkYellow;
                    break;
                //case '│':
                //    Console.ForegroundColor = ConsoleColor.Yellow;
                //    Console.BackgroundColor = ConsoleColor.DarkYellow;
                //    break;
                #endregion

                #region Consumables
                case '¢':
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    break;
                #endregion

                //Player
                case 'è':
                    Console.ForegroundColor = ConsoleColor.DarkMagenta;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;

                //Enemies 
                case 'Ü':
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                case 'Ö':
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
                //Indoor Floor
                case '#':
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.BackgroundColor = ConsoleColor.Black;
                    break;
            }
        }
    }
}