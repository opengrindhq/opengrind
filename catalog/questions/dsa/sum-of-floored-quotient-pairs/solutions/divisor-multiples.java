class Solution {
    public int sumOfFlooredPairs(int[] nums) {
        final long MOD = 1_000_000_007L;
        int top = 0;
        for (int x : nums) top = Math.max(top, x);
        long[] count = new long[top + 2];
        long[] atLeast = new long[top + 2];
        for (int x : nums) count[x]++;
        for (int m = top; m >= 1; m--) {
            long above = atLeast[m + 1];
            atLeast[m] = above + count[m];
        }
        long total = 0;
        for (int d = 1; d <= top; d++) {
            long copies = count[d];
            if (copies == 0) continue;
            // The quotient x / d is how many multiples of d are at most x, so all the quotients by d
            // add up to the numbers that reach each multiple.
            long s = 0;
            for (int multiple = d; multiple <= top; multiple += d) {
                long reached = atLeast[multiple];
                s += reached;
            }
            long share = (copies * s) % MOD;
            total = (total + share) % MOD;
        }
        return (int) total;
    }
}
