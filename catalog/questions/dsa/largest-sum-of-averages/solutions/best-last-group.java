class Solution {
    public double largestSumOfAverages(int[] nums, int k) {
        int n = nums.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        double neg = Double.NEGATIVE_INFINITY;
        // best[i]: the best score for the first i elements, with the current number of groups.
        double[] best = new double[n + 1];
        java.util.Arrays.fill(best, neg);
        for (int i = 1; i <= n; i++) best[i] = (double) prefix[i] / i;
        // Splitting a group never lowers the score, so using exactly k groups gives the best cut.
        for (int groups = 2; groups <= k; groups++) {
            double[] next = new double[n + 1];
            java.util.Arrays.fill(next, neg);
            for (int i = groups; i <= n; i++) {
                for (int j = groups - 1; j < i; j++) {
                    double value = best[j] + (double) (prefix[i] - prefix[j]) / (i - j);
                    next[i] = Math.max(next[i], value);
                }
            }
            best = next;
        }
        return best[n];
    }
}
