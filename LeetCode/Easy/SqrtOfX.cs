namespace LeetCode.Easy
{
    public static class SqrtOfX
    {
        // https://leetcode.com/problems/sqrtx/submissions/2214219585/

        public static int MySqrt(long x)
        {
            long inicio = 0;
            long final = 10;

            while (true)
            {
                long y = final * final;

                if(y > x)
                {
                    break;
                }
                else
                {
                    inicio = final;
                    final = y;
                }
            }

            while (true)
            {
                long meio = (inicio + final) / 2;

                long quadradoMeio = meio * meio;
                long quadradoMeioMaisUm = (meio + 1) * (meio + 1);

                if(quadradoMeio <= x && quadradoMeioMaisUm > x)
                {
                    return Convert.ToInt32(meio);
                }
                else if(quadradoMeio > x)
                {
                    final = meio;
                }
                else if(quadradoMeio < x)
                {
                    inicio = meio;
                }
            }
        }
    }
}
