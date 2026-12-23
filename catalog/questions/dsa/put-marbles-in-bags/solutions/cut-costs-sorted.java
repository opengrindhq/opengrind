class Solution {
    public long putMarbles(int[] weights, int k) {
        if (k == 1) return 0;
        int n = weights.length;
        // A cut between two marbles adds both of their weights to the score.
        long[] costs = new long[n - 1];
        for (int i = 0; i + 1 < n; i++) {
            long left = weights[i], right = weights[i + 1];
            long cost = left + right;
            costs[i] = cost;
        }
        long[] ranked = costs.clone();
        Arrays.sort(ranked);
        int cuts = k - 1;
        long top_sum = 0, bottom_sum = 0;
        for (int j = 0; j < cuts; j++) {
            long top = ranked[ranked.length - 1 - j];
            long bottom = ranked[j];
            top_sum += top;
            bottom_sum += bottom;
        }
        return top_sum - bottom_sum;
    }
}
