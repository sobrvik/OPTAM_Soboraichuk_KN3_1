using System;
using System.Collections.Generic;

class Program
{
    // розмір лабіринту (мають бути непарні числа, щоб коридори були 1 клітинку завширшки)
    const int WIDTH = 31;
    const int HEIGHT = 21;

    // true = стіна, false = прохід
    static bool[,] wall = new bool[HEIGHT, WIDTH];
    static Random rng = new Random();

    static void Main()
    {
        // 1) генерація лабіринту
        InitWalls();
        GenerateMazeDFS(1, 1);

        // старт/фініш
        var start = (y: 1, x: 1);
        var end   = (y: HEIGHT - 2, x: WIDTH - 2);

        // на всяк випадок переконаємось, що S та E — проходи
        wall[start.y, start.x] = false;
        wall[end.y, end.x] = false;

        // пошук шляху BFS
        var path = BfsPath(start, end);

        // вивід
        PrintMaze(start, end, path);

        Console.WriteLine();
        Console.WriteLine("Легенда: '#' — стіна, пробіл — прохід, 'S' — старт, 'E' — фініш, '*' — знайдений шлях.");
        Console.WriteLine("Змініть WIDTH/HEIGHT для іншого розміру (НЕпарні).");
    }

    // заповнюємо все стінами
    static void InitWalls()
    {
        for (int y = 0; y < HEIGHT; y++)
            for (int x = 0; x < WIDTH; x++)
                wall[y, x] = true;
    }

    // рухаємось клітинками через одну (крок 2), пробиваючи стіни між ними
    static void GenerateMazeDFS(int y, int x)
    {
        wall[y, x] = false;

        // Чотири напрямки з кроком 2
        var dirs = new List<(int dy, int dx)> { (-2,0), (2,0), (0,-2), (0,2) };
        Shuffle(dirs);

        foreach (var (dy, dx) in dirs)
        {
            int ny = y + dy;
            int nx = x + dx;

            if (Inside(ny, nx) && wall[ny, nx])
            {
                // пробиваємо стіну між поточною та наступною клітинкою
                wall[y + dy/2, x + dx/2] = false;
                GenerateMazeDFS(ny, nx);
            }
        }
    }

    static bool Inside(int y, int x)
    {
        return y > 0 && y < HEIGHT - 1 && x > 0 && x < WIDTH - 1;
    }

    static void Shuffle<T>(IList<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    // пошук найкоротшого шляху у сітці проходів (BFS)
    static List<(int y,int x)> BfsPath((int y,int x) start, (int y,int x) end)
    {
        var q = new Queue<(int y,int x)>();
        var seen = new bool[HEIGHT, WIDTH];
        var parent = new (int y,int x)[HEIGHT, WIDTH];

        q.Enqueue(start);
        seen[start.y, start.x] = true;
        parent[start.y, start.x] = (-1, -1);

        int[] DY = { -1, 1, 0, 0 };
        int[] DX = { 0, 0, -1, 1 };

        while (q.Count > 0)
        {
            var cur = q.Dequeue();
            if (cur == end) break;

            for (int k = 0; k < 4; k++)
            {
                int ny = cur.y + DY[k];
                int nx = cur.x + DX[k];

                if (ny >= 0 && ny < HEIGHT && nx >= 0 && nx < WIDTH &&
                    !wall[ny, nx] && !seen[ny, nx])
                {
                    seen[ny, nx] = true;
                    parent[ny, nx] = cur;
                    q.Enqueue((ny, nx));
                }
            }
        }

        // відновлюємо шлях, якщо досягли фінішу
        var path = new List<(int y,int x)>();
        if (!seen[end.y, end.x]) return path; // шляху нема

        var cur2 = end;
        while (cur2.y != -1)
        {
            path.Add(cur2);
            cur2 = parent[cur2.y, cur2.x];
        }
        path.Reverse();
        return path;
    }

    static void PrintMaze((int y,int x) start, (int y,int x) end, List<(int y,int x)> path)
    {
        // позначимо шлях у тимчасовому масиві символів
        char[,] view = new char[HEIGHT, WIDTH];
        for (int y = 0; y < HEIGHT; y++)
            for (int x = 0; x < WIDTH; x++)
                view[y, x] = wall[y, x] ? '#' : ' ';

        foreach (var (py, px) in path)
            view[py, px] = '*';

        view[start.y, start.x] = 'S';
        view[end.y, end.x] = 'E';

        for (int y = 0; y < HEIGHT; y++)
        {
            for (int x = 0; x < WIDTH; x++)
                Console.Write(view[y, x]);
            Console.WriteLine();
        }
    }
}