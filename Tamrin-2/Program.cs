// tamrin2(6) parhamkarimi
while (true)
{
    Console.WriteLine("dota adad bego:");
    int n = int.Parse(Console.ReadLine());
    int m = int.Parse(Console.ReadLine());
    if (n > m)
    {
        int temp = n;
        n = m;
        m = temp;
    }
    Console.WriteLine("liste adad aval bein n va m:");
    for (int x = n; x <= m; x++)
    {
        if (x < 2) continue;
        bool isPrime = true;
        for (int k = 2; k <= x / 2; k++)
        {
            if (x % k == 0)
            {
                isPrime = false;
                break;
            }
        }
        if (isPrime)
        {
            Console.Write(x + " ");
        }
    }
    Console.WriteLine();
    Console.WriteLine("hads goldbach (baraye adad zoj > 2):");
    for (int x = n; x <= m; x++)
    {
        if (x % 2 == 0 && x > 2)
        {
            for (int i = 2; i <= x / 2; i++)
            {
                bool isPrimeI = true;
                for (int k = 2; k <= i / 2; k++)
                {
                    if (i % k == 0)
                    {
                        isPrimeI = false;
                        break;
                    }
                }
                if (isPrimeI)
                {
                    int j = x - i;
                    bool isPrimeJ = true;
                    for (int k = 2; k <= j / 2; k++)
                    {
                        if (j % k == 0)
                        {
                            isPrimeJ = false;
                            break;
                        }
                    }
                    if (isPrimeJ)
                    {
                        Console.WriteLine(x + ": " + i + " + " + j);
                        break;
                    }
                }
            }
        }
    }
    Console.WriteLine("hads lemoyne (baraye adad fard > 5):");
    for (int x = n; x <= m; x++)
    {
        if (x % 2 != 0 && x > 5)
        {
            for (int i = 2; i < x; i++)
            {
                bool isPrimeI = true;
                for (int k = 2; k <= i / 2; k++)
                {
                    if (i % k == 0)
                    {
                        isPrimeI = false;
                        break;
                    }
                }
                if (isPrimeI)
                {
                    int j = (x - i) / 2;
                    bool isPrimeJ = true;
                    for (int k = 2; k <= j / 2; k++)
                    {
                        if (j % k == 0)
                        {
                            isPrimeJ = false;
                            break;
                        }
                    }
                    if (isPrimeJ && i + 2 * j == x)
                    {
                        Console.WriteLine(x + ": " + i + " + 2*" + j);
                        break;
                    }
                }
            }
        }
    }
}