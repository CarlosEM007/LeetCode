namespace LeetCode.Easy
{
    public static class ClimbingStairs
    {
        public static int ClimbStairs(int n)
        {
            int somaAnteriorUm = 1;
            int somaAnteriorDois = 2;

            int x = 0;

            if(n > 2)
            {
                for (int i = 3; i <= n; i++)
                {
                    x = somaAnteriorUm + somaAnteriorDois;

                    somaAnteriorUm = somaAnteriorDois;
                    somaAnteriorDois = x;
                }
            }
            else
            {
                return n;
            }

            return x;
        }
    }
}
