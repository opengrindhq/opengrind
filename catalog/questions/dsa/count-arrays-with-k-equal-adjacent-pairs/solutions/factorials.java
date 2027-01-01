class Solution {
    private static final long MOD = 1_000_000_007L;

    private static long modPow(long base, long exp) {
        long result = 1;
        base %= MOD;
        while (exp > 0) {
            if ((exp & 1) == 1) result = result * base % MOD;
            base = base * base % MOD;
            exp >>= 1;
        }
        return result;
    }

    public int countGoodArrays(int n, int m, int k) {
        int spots = n - 1, changes = spots - k;
        // shapes = spots! / (k! * changes!), with the division done by a modular inverse.
        long orders = 1, repeats = 1;
        for (int placed = 2; placed <= spots; placed++) orders = orders * placed % MOD;
        for (int copy = 2; copy <= k; copy++) repeats = repeats * copy % MOD;
        for (int change = 2; change <= changes; change++) repeats = repeats * change % MOD;
        long undo = modPow(repeats, MOD - 2);
        long shapes = orders * undo % MOD;
        long fills = m * modPow(m - 1, changes) % MOD;
        long answer = shapes * fills % MOD;
        return (int) answer;
    }
}
