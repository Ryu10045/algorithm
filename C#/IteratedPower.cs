namespace MyAlgorithm;

public static class MathUtil
{
    public static long IteratedPower(long b, long e, long mod = long.MaxValue)
    {
        if (b == 0) return 0;
        if (e == 1) return b % mod;

        long ans = 1;
        if (mod == 1)
        {
            while (e > 0)
            {
                if ((e & 1) == 1) ans = ans * ans;
                e >>= 1;
                b = b * b;
            }
            return ans;
        }
        else
        {
            while (e > 0)
            {
                if ((e & 1) == 1) ans = ans * ans % mod;
                e >>= 1;
                b = b * b % mod;
            }
            return ans;
        }
    }
}