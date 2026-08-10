using System;
using System.Threading;
using EZInput;

class Program
{
    static void Main(string[] args)
    {
        Console.CursorVisible = false;

        int playerX = 4;
        int playerY = 4;

        char[,] maze = new char[10, 10] {
            { '%', '%', '%', '%', '%', '%', '%', '%', '%', '%'},
            { '%', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', '%'},
            { '%', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', '%'},
            { '%', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', '%'},
            { '%', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', '%'},
            { '%', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', '%'},
            { '%', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', '%'},
            { '%', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', '%'},
            { '%', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', '%'},
            { '%', '%', '%', '%', '%', '%', '%', '%', '%', '%'}
        };

        printMaze(maze);

        Console.SetCursorPosition(playerY, playerX);
        Console.Write("P");

        while (true)
        {
            Thread.Sleep(100);

            if (Keyboard.IsKeyPressed(Key.UpArrow))
                movePlayerUp(maze, ref playerX, ref playerY);

            if (Keyboard.IsKeyPressed(Key.DownArrow))
                movePlayerDown(maze, ref playerX, ref playerY);

            if (Keyboard.IsKeyPressed(Key.LeftArrow))
                movePlayerLeft(maze, ref playerX, ref playerY);

            if (Keyboard.IsKeyPressed(Key.RightArrow))
                movePlayerRight(maze, ref playerX, ref playerY);
        }
    }

    static void printMaze(char[,] maze)
    {
        for (int i = 0; i < 10; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                Console.Write(maze[i, j]);
            }
            Console.WriteLine();
        }
    }

    static void movePlayerUp(char[,] maze, ref int playerX, ref int playerY)
    {
        if (maze[playerX - 1, playerY] == ' ')
        {
            maze[playerX, playerY] = ' ';
            Console.SetCursorPosition(playerY, playerX);
            Console.Write(" ");

            playerX--;

            Console.SetCursorPosition(playerY, playerX);
            Console.Write("P");
        }
    }

    static void movePlayerDown(char[,] maze, ref int playerX, ref int playerY)
    {
        if (maze[playerX + 1, playerY] == ' ')
        {
            maze[playerX, playerY] = ' ';
            Console.SetCursorPosition(playerY, playerX);
            Console.Write(" ");

            playerX++;

            Console.SetCursorPosition(playerY, playerX);
            Console.Write("P");
        }
    }

    static void movePlayerLeft(char[,] maze, ref int playerX, ref int playerY)
    {
        if (maze[playerX, playerY - 1] == ' ')
        {
            maze[playerX, playerY] = ' ';
            Console.SetCursorPosition(playerY, playerX);
            Console.Write(" ");

            playerY--;

            Console.SetCursorPosition(playerY, playerX);
            Console.Write("P");
        }
    }

    static void movePlayerRight(char[,] maze, ref int playerX, ref int playerY)
    {
        if (maze[playerX, playerY + 1] == ' ')
        {
            maze[playerX, playerY] = ' ';
            Console.SetCursorPosition(playerY, playerX);
            Console.Write(" ");

            playerY++;

            Console.SetCursorPosition(playerY, playerX);
            Console.Write("P");
        }
    }
}
