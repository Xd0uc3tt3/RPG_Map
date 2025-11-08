using System;

namespace TextRPGMap
{
    class Program
    {
        static char[,] map =
        {
            { '^','^','^','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'' },
            { '^','^','\'','\'','*','*','\'','\'','\'','\'','\'','\'','\'','\'','\'','~','~','~','\'','\'','\'','\'','\'','\'' },
            { '^','^','\'','\'','*','*','\'','\'','\'','\'','\'','\'','\'','\'','~','~','~','\'','\'','\'','\'','\'','\'','\'' },
            { '^','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'' },
            { '\'','\'','\'','~','~','~','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'' },
            { '\'','\'','\'','~','~','~','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'' },
            { '\'','\'','\'','~','~','~','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','^','^','\'','\'','\'','\'','\'','\'' },
            { '\'','\'','\'','\'','~','~','~','\'','\'','\'','\'','\'','\'','^','^','^','^','\'','\'','\'','\'','\'','\'','\'' },
            { '\'','\'','\'','\'','~','~','~','\'','\'','\'','\'','\'','\'','\'','^','^','^','^','\'','\'','\'','\'','\'','\'' },
            { '\'','\'','\'','\'','\'','~','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'' },
            { '\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'','\'' },
        };

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("DisplayMap():");
            DisplayMap();
            Console.WriteLine();

            Console.WriteLine("DisplayMap(2):");
            DisplayMap(2);
            Console.WriteLine();

            Console.WriteLine("DisplayMap(3):");
            DisplayMap(3);
            Console.WriteLine();
        }

        static void DisplayMap()
        {
            int rows = map.GetLength(0);
            int cols = map.GetLength(1);

            DrawBorder(cols);

            for (int r = 0; r < rows; r++)
            {
                Console.Write("|");
                for (int c = 0; c < cols; c++)
                {
                    Console.Write(map[r, c]);
                }
                Console.WriteLine("|");
            }

            DrawBorder(cols);
        }

        static void DisplayMap(int scale)
        {
            if (scale < 1)
            {
                DisplayMap();
                return;
            }

            int rows = map.GetLength(0);
            int cols = map.GetLength(1);

            DrawBorder(cols * scale);

            for (int r = 0; r < rows; r++)
            {
                for (int v = 0; v < scale; v++)
                {
                    Console.Write("|");
                    for (int c = 0; c < cols; c++)
                    {
                        for (int h = 0; h < scale; h++)
                        {
                            Console.Write(map[r, c]);
                        }
                    }
                    Console.WriteLine("|");
                }
            }

            DrawBorder(cols * scale);
        }
        static void DrawBorder(int length)
        {
            Console.Write("+");
            for (int i = 0; i < length; i++)
                Console.Write("-");
            Console.WriteLine("+");
        }
    }
}
