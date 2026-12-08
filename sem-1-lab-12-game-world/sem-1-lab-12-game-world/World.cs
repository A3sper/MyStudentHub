using GameReplay;
using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace GameReplay;

public class World
{
    public int Width, Height;
    public Player Player;
    private GameObject?[,] Objects;
    private char[,] Cells;

    public static World Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        World world = new World();
        world.Width = int.Parse(lines[0].Split('|')[0]);
        world.Height = int.Parse(lines[0].Split("|")[1]);
        world.Cells = new char[world.Height, world.Width];
        world.Objects = new GameObject?[world.Height, world.Width];
        world.Player = new Player();
        CreateCells(world, lines);
        return world;
    }

    private static void CreateCells(World world, string[] lines)
    {
        for(int i = 1; i <= world.Height; i++)
        { 
            for(int j = 0; j < world.Width; j++)
            {
                world.Cells[i-1, j] = lines[i][j];
                switch ((char)lines[i][j]) 
                {
                    case 'M':
                        world.Objects[i-1, j] = new Monster(j, i - 1);
                        break;
                    case 'F':
                        world.Objects[i-1, j] = new Campfire(j, i - 1);
                        break;
                    case 'C':
                        world.Objects[i-1, j] = new Chest(j, i - 1);
                        break;
                }
                
            }
        }
    }

    public GameObject? FindAt(int x, int y)
    {
        if (x >= 0 && y >= 0 && x < Width && y < Height)
        {
            return Objects[y, x];
        }
        return null;
    }

    public IReadOnlyList<string> GetMapRows()
    {
        List<string> Map = new List<string>();
        for (int i = 0; i < Height; i++)
        {
            string row = "";
            for(int j = 0; j < Width; j++)
            {
                if (Objects[i, j] != null)
                {
                    row += Objects[i, j].MapSymbol;
                }
                else
                {
                    row += Cells[i, j];
                }
            }
            Map.Add(row);
        }
        return Map;
    }


}

