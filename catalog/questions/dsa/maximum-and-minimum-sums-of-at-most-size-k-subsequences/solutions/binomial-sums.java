class Solution {
    private static final long MOD = 1_000_000_007L;

    private static long powMod(long b, long e) {
        long result = 1;
        b %= MOD;
        while (e > 0) {
            if ((e & 1) == 1) result = result * b % MOD;
            b = b * b % MOD;
            e >>= 1;
        }
        return result;
    }

    public int minMaxSums(int[] nums, int k) {
        int n = nums.length;
        long[] a = new long[n];
        for (int i = 0; i < n; i++) {
            a[i] = nums[i];
        }
        Arrays.sort(a);
        int r = k - 2;

        long[] ways = new long[n + 1];
        long[] prefix = new long[n + 1];
        if (r >= 0) {
            long[] fact = new long[n + 1];
            long[] inv = new long[n + 1];
            fact[0] = 1;
            for (int j = 1; j <= n; j++) fact[j] = fact[j - 1] * j % MOD;
            inv[n] = powMod(fact[n], MOD - 2);
            for (int j = n; j >= 1; j--) inv[j - 1] = inv[j] * j % MOD;
            ways[0] = 1;
            for (int m = 1; m <= n - 2; m++) {
                // Each old pick leaves the new element out or takes it, but a pick of r is full.
                long old = ways[m - 1];
                long full = (m - 1 < r) ? 0 : fact[m - 1] * inv[r] % MOD * inv[m - 1 - r] % MOD;
                ways[m] = ((2 * old - full) % MOD + MOD) % MOD;
            }
        }

        long running = 0;
        for (int m = 0; m < n - 1; m++) {
            running = (running + ways[m]) % MOD;
            prefix[m] = running;
        }

        long total = 0;
        for (int i = 0; i < n; i++) {
            long value = a[i];
            long asSmallest = (n - 2 - i >= 0) ? prefix[n - 2 - i] : 0;
            long asLargest = (i - 1 >= 0) ? prefix[i - 1] : 0;
            // Alone, it is both the smallest and the largest, so it counts twice.
            long added = value * ((2 + asSmallest + asLargest) % MOD) % MOD;
            total = (total + added) % MOD;
        }
        return (int) total;
    }
}
