using System;
using System.Collections.Generic;

class Pyramid<T>
{
    private readonly List<T> a = new List<T>();
    private readonly Comparison<T> cmp;

    public Pyramid(Comparison<T> comparison)
    {
        cmp = comparison;
    }

    public int Count
    {
        get
        {
            return a.Count;
        }
    }

    public T Top()
    {
        if (a.Count == 0)
        {
            throw new InvalidOperationException("Пирамида пуста");
        }
        return a[0];
    }

    public void Add(T x)
    {
        a.Add(x);
        int i = a.Count - 1;
        while (i > 0 && cmp(x, a[(i - 1) / 2]) > 0)
        {
            a[i] = a[(i - 1) / 2];
            i = (i - 1) / 2;
        }
        a[i] = x;
    }

    public void Pop()
    {
        if (a.Count == 0)
        {
            throw new InvalidOperationException("Пирамида пуста");
        }

        T last = a[a.Count - 1];
        a.RemoveAt(a.Count - 1);
        int n = a.Count;
        if (n == 0)
        {
            return;
        }

        int i = 0;
        while (true)
        {
            int l = 2 * i + 1;
            if (l >= n)
            {
                break;
            }
            int r = l + 1;
            int c = (r < n && cmp(a[r], a[l]) > 0) ? r : l;
            if (cmp(a[c], last) <= 0)
            {
                break;
            }
            a[i] = a[c];
            i = c;
        }
        a[i] = last;
    }

    public void DisplayArray()
    {
        foreach (var x in a)
        {
            Console.Write(x + " ");
        }
        Console.WriteLine();
    }

    public void DisplayTree()
    {
        int n = a.Count;
        if (n == 0)
        {
            Console.WriteLine("(пусто)");
            return;
        }

        int levels = (int)Math.Floor(Math.Log2(n)) + 1;
        int j = 0;
        for (int l = 0; l < levels; l++)
        {
            int slot = 4 << (levels - 1 - l);
            for (int k = 0; k < (1 << l) && j < n; k++, j++)
            {
                string s = a[j].ToString();
                Console.Write(s.PadLeft((slot + s.Length) / 2).PadRight(slot));
            }
            Console.WriteLine();
            Console.WriteLine();
        }
    }
}

struct Edge
{
    public int From;
    public int To;
    public int W;

    public Edge(int from, int to, int w)
    {
        From = from;
        To = to;
        W = w;
    }

    public override string ToString()
    {
        return string.Format("{0}-{1}({2})", (char)('a' + From), (char)('a' + To), W);
    }
}

class DSU
{
    private readonly int[] p;

    public DSU(int n)
    {
        p = new int[n];
        for (int i = 0; i < n; i++)
        {
            p[i] = i;
        }
    }

    public int Find(int x)
    {
        if (p[x] != x)
        {
            p[x] = Find(p[x]);
        }
        return p[x];
    }

    public bool Union(int x, int y)
    {
        x = Find(x);
        y = Find(y);
        if (x == y)
        {
            return false;
        }
        p[x] = y;
        return true;
    }
}

class Program
{
    static void HeapSort(int[] mas)
    {
        var h = new Pyramid<int>((x, y) => y.CompareTo(x));
        foreach (int x in mas)
        {
            h.Add(x);
        }
        for (int i = 0; i < mas.Length; i++)
        {
            mas[i] = h.Top();
            h.Pop();
        }
    }

    static List<Edge> Kruskal(int n, List<Edge> edges)
    {
        var heap = new Pyramid<Edge>((x, y) => y.W.CompareTo(x.W));
        foreach (var e in edges)
        {
            heap.Add(e);
        }

        var dsu = new DSU(n);
        var result = new List<Edge>();
        while (heap.Count > 0 && result.Count < n - 1)
        {
            Edge e = heap.Top();
            heap.Pop();
            if (dsu.Union(e.From, e.To))
            {
                result.Add(e);
            }
        }
        return result;
    }

    static List<Edge> Prim(int n, List<Edge> edges, int start)
    {
        var adj = new List<Edge>[n];
        for (int i = 0; i < n; i++)
        {
            adj[i] = new List<Edge>();
        }
        foreach (var e in edges)
        {
            adj[e.From].Add(e);
            adj[e.To].Add(new Edge(e.To, e.From, e.W));
        }

        var heap = new Pyramid<Edge>((x, y) => y.W.CompareTo(x.W));
        var visited = new bool[n];
        var result = new List<Edge>();

        visited[start] = true;
        foreach (var e in adj[start])
        {
            heap.Add(e);
        }

        while (heap.Count > 0 && result.Count < n - 1)
        {
            Edge e = heap.Top();
            heap.Pop();
            if (visited[e.To])
            {
                continue;
            }
            visited[e.To] = true;
            result.Add(e);
            foreach (var next in adj[e.To])
            {
                if (!visited[next.To])
                {
                    heap.Add(next);
                }
            }
        }
        return result;
    }

    static void PrintMst(string title, List<Edge> mst)
    {
        Console.WriteLine(title);
        int sum = 0;
        foreach (var e in mst)
        {
            Console.WriteLine("  " + e);
            sum += e.W;
        }
        Console.WriteLine("  Суммарный вес: " + sum);
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var rnd = new Random();

        Console.WriteLine("Пирамида");
        var pyr = new Pyramid<int>((x, y) => x.CompareTo(y));
        for (int i = 0; i < 15; i++)
        {
            pyr.Add(rnd.Next(100));
        }
        Console.Write("Массив пирамиды: ");
        pyr.DisplayArray();
        Console.WriteLine("Дерево:");
        pyr.DisplayTree();
        Console.WriteLine("Максимум: " + pyr.Top());
        pyr.Pop();
        Console.Write("После удаления максимума: ");
        pyr.DisplayArray();

        Console.WriteLine();
        Console.WriteLine("Пирамидальная сортировка");
        int[] mas = new int[15];
        for (int i = 0; i < mas.Length; i++)
        {
            mas[i] = rnd.Next(100);
        }
        Console.WriteLine("До:    " + string.Join(" ", mas));
        HeapSort(mas);
        Console.WriteLine("После: " + string.Join(" ", mas));

        Console.WriteLine();
        Console.WriteLine("Каркас взвешенного графа");
        const int a = 0, b = 1, c = 2, d = 3, e_ = 4, f = 5, g = 6, h = 7, i_ = 8;
        var edges = new List<Edge>
        {
            new Edge(a, b, 4),
            new Edge(a, h, 8),
            new Edge(b, c, 8),
            new Edge(b, h, 11),
            new Edge(c, d, 7),
            new Edge(c, i_, 2),
            new Edge(c, f, 4),
            new Edge(d, e_, 9),
            new Edge(d, f, 14),
            new Edge(e_, f, 10),
            new Edge(f, g, 2),
            new Edge(g, h, 1),
            new Edge(g, i_, 6),
            new Edge(h, i_, 7)
        };

        PrintMst("Алгоритм Крускала:", Kruskal(9, edges));
        PrintMst("Алгоритм Прима (старт - вершина a):", Prim(9, edges, a));
    }
}