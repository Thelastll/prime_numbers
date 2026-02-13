using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prime_number
{
    public static class Program
    {
        public static int[] new_array(int[] x)
        {
            int[] y = new int[x.Length + 1];

            for (int k = 0; k < x.Length; k++)
            {
                y[k] = x[k];
            }

            return y;
        }

        public static void Main()
        {
            int x = 100000;
            int[] lpn = new int[0];
            bool prime = true;

            for (int i = 1; i <= x; i++)
            {
                prime = true;
                foreach (int j in lpn)
                {
                    if (i / 2 < j)
                    {
                        break;
                    }

                    if (i % j != 0 || j == 1 || i == j)
                    {
                        continue;
                    }
                    prime = false;
                    break;
                }
                if (prime)
                {
                    lpn = new_array(lpn);
                    lpn[lpn.Length - 1] = i;
                    Console.WriteLine(i);
                }
            }
            Console.ReadKey();
        }
    }
}
