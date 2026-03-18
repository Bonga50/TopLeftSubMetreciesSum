using TopLeftSubMetreciesSum;

Console.WriteLine("Hello, World!");
TopLefSubMetrixSolution solution = new TopLefSubMetrixSolution();


solution.CountSubmatrices(new int[][]
{
    new int[] { 7, 2, 9 },
    new int[] { 1, 5, 0 },
    new int[] { 2, 6, 6 }
}, 20);

solution.CountSubmatrices(new int[][]
{
    new int[] { 7, 6, 3 },
    new int[] { 6, 6, 1 }
}, 18);

solution.CountSubmatrices(new int[][]
{
    new int[] { 7,7,10,9 },
    new int[] { 10, 5, 10, 3 }
}, 54);