class Solution {
    public int sumOfFlooredPairs(int[] nums) {
        final long MOD = 1_000_000_007L;
        int top = 0;
        for (int x : nums) top = Math.max(top, x);
        long[] count = new long[top + 2];
        long[] atLeast = new long[top + 2];
        for (int x : nums) count[x]++;
        for (int m = top; m >= 1; m--) atLeast[m] = atLeast[m + 1] + count[m];
        long total = 0;
        for (int d = 1; d <= top; d++) {
            if (count[d] == 0) continue;
            // Summing the quotient of every number by d counts, for each multiple m of d, the numbers at least m.
            long s = 0;
            for (int m = d; m <= top; m += d) s += atLeast[m];
            total = (total + (count[d] * s) % MOD) % MOD;
        }
        return (int) total;
    }
}
