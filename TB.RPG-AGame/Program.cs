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
        static int y;
        static int x;
        //
        static char player = 'è';
        static char enemyU = 'Ü';
        static char enemyO = 'Ö';
        static char coin = '¢';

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
            
            Console.WriteLine("Text Based RPG - A Game");
            Console.WriteLine();

            PrintMap();

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey(true);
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
            ConvertMapData();

            for (y = 0; y < mapHeight; y++)
            {
                for (x = 0; x < mapWidth; x++)
                {
                    ColourTheMap();
                    Console.Write(map[x, y]);
                }
                Console.WriteLine();
            }
            //Set the console colors back to default after printing the map
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.BackgroundColor = ConsoleColor.Black;
        }

        static void ColourTheMap()
        {
            //
            switch (map[x, y])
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
            }
        }
    }
}