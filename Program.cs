using System;

namespace leetcode_3516
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            // 範例呼叫
            int result = FindClosest(3, 7, 5);
            Console.WriteLine(result);
        }

        // 回傳值 int 
        public static int FindClosest(int x, int y, int z)
        {
            // 1.輸入
            int dX = x - z;
            int dY = y - z;

            // 2.處理
            if (dX < 0) dX = -dX;
            if (dY < 0) dY = -dY;

            // 3.輸出
            if (dX < dY)
            {
                return 1;
            }
            else if (dX > dY)
            {
                return 2;
            }
            else
            {
                return 0;
            }
        }
    }
}