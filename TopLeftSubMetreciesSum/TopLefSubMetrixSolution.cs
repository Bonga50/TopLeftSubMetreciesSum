using System;
using System.Collections.Generic;
using System.Text;

namespace TopLeftSubMetreciesSum
{
    internal class TopLefSubMetrixSolution
    {
        /*
         * You are given a 0-indexed integer matrix grid and an integer k.

            Return the number of submatrices that contain the top-left element of the grid, and have a sum less than or equal to k.
         */
        public int CountSubmatrices(int[][] grid, int k)
        {
            int count = 0;
            int[][] sums = new int[grid.Length][];

            for (int i = 0; i < grid.Length; i++)
            {
                int tempSum = 0;
                int rowSum = 0;
                sums[i] = new int[grid[i].Length];
                for (int j = 0; j < grid[i].Length; j++)
                {
                    
                    rowSum += grid[i][j];
                    if (i > 0)
                    {
                        tempSum = rowSum + sums[i - 1][j];
                    }
                    else
                    {
                        tempSum = rowSum;
                    }

                    if (tempSum<=k)
                    {
                        count++;
                    }

                    sums[i][j] = tempSum;
                }
            }

            return count;
        }
    }
}
