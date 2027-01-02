class Solution {
    public long maximumSum(int[] nums) {
        int n = nums.length;
        // leftover[i] is the squarefree part of i: every square factor of i is divided out.
        int[] leftover = new int[n + 1];
        for (int i = 0; i <= n; i++) leftover[i] = i;
        for (int d = 2; d * d <= n; d++) {
            int sq = d * d;
            for (int m = sq; m <= n; m += sq) {
                while (leftover[m] % sq == 0) leftover[m] /= sq;
            }
        }
        // Two positions multiply to a square exactly when their leftovers match.
        long[] sums = new long[n + 1];
        for (int i = 1; i <= n; i++) {
            int k = leftover[i];
            int value = nums[i - 1];
            long total = sums[k] + value;
            sums[k] = total;
        }
        long best = 0;
        for (long s : sums) best = Math.max(best, s);
        return best;
    }
}
