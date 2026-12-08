class Solution {
    public int magicalProductSum(int m, int k, int[] nums) {
        final long MOD = 1000000007L;
        long[] fact = new long[m + 1];
        fact[0] = 1;
        for (int i = 1; i <= m; i++) fact[i] = fact[i - 1] * i % MOD;
        // dp[picked][carry][bits]
        long[][][] dp = new long[m + 1][m + 1][k + 1];
        dp[0][0][0] = 1;
        for (int value : nums) {
            long[] weight = new long[m + 1];
            for (int c = 0; c <= m; c++) weight[c] = power(value, c, MOD) * power(fact[c], MOD - 2, MOD) % MOD;
            long[][][] nxt = new long[m + 1][m + 1][k + 1];
            for (int picked = 0; picked <= m; picked++)
                for (int carry = 0; carry <= m; carry++)
                    for (int bits = 0; bits <= k; bits++) {
                        long w = dp[picked][carry][bits];
                        if (w == 0) continue;
                        for (int c = 0; picked + c <= m; c++) {
                            int total = carry + c;
                            int newBits = bits + (total & 1);
                            if (newBits > k) continue;
                            nxt[picked + c][total >> 1][newBits] = (nxt[picked + c][total >> 1][newBits] + w * weight[c]) % MOD;
                        }
                    }
            dp = nxt;
        }
        long result = 0;
        for (int carry = 0; carry <= m; carry++)
            for (int bits = 0; bits <= k; bits++)
                if (bits + Integer.bitCount(carry) == k)
                    result = (result + dp[m][carry][bits]) % MOD;
        return (int) (result * fact[m] % MOD);
    }

    private static long power(long base, long exp, long mod) {
        long r = 1;
        base %= mod;
        while (exp > 0) {
            if ((exp & 1) == 1) r = r * base % mod;
            base = base * base % mod;
            exp >>= 1;
        }
        return r;
    }
}
