class Solution {
    public long putMarbles(int[] weights, int k) {
        if (k == 1) return 0;
        int n = weights.length;
        long[] costs = new long[n - 1];
        for (int i = 0; i + 1 < n; i++) {
            costs[i] = (long) weights[i] + weights[i + 1];
        }
        Arrays.sort(costs);
        long total = 0;
        int cuts = k - 1;
        for (int i = 0; i < cuts; i++) {
            total += costs[costs.length - 1 - i] - costs[i];
        }
        return total;
    }
}
