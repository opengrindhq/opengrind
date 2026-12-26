class Solution {
    public int maxSumWithLengthBounds(int[] profit, int low, int high) {
        int n = profit.length;
        int[] prefix = new int[n + 1];  // prefix[k]: the total of the first k days
        for (int k = 0; k < n; k++) prefix[k + 1] = prefix[k] + profit[k];
        int best = Integer.MIN_VALUE;
        for (int j = low; j <= n; j++) {
            int oldest = Math.max(0, j - high);
            for (int i = oldest; i <= j - low; i++) {
                int total = prefix[j] - prefix[i];
                best = Math.max(best, total);
            }
        }
        return best;
    }
}
