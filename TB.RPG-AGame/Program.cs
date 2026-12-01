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
            //PrintRawMap();//not how we want to display the map
            ConvertMapData();
            PrintMap();
            Console.BackgroundColor = ConsoleColor.Black;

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

            //░ = Grass ▓ = Path  ≈ = water
            //¢ = coin  Ü = Enemy ò = Player
            //║ = Walls ─ = Doors Φ = Trees

            //Obsticlas
            //║,═,╝,╗,╚,╔,╨,╥,╡,╞, = Walls
            //─,│ = Doors, Φ = Trees, ≈ = water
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
            for (y = 0; y < mapHeight; y++)
            {
                for (x = 0; x < mapWidth; x++)
                {
                    ColourTheMap();
                    Console.Write(map[x, y]);
                }
                Console.WriteLine();
            }
        }

        static void ColourTheMap()
        {
            //make this a switch?
            if (map[x,y] == '░')
            {
                Console.BackgroundColor = ConsoleColor.Green;
                Console.ForegroundColor = ConsoleColor.DarkGreen;

            }
            else if(map[x, y] == '▓')
            {
                Console.BackgroundColor = ConsoleColor.DarkYellow;
                Console.ForegroundColor = ConsoleColor.Yellow;

            }
        }
    }
}