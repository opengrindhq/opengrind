class Solution {
    public int minPartitionCost(int[] positions, int[] fees, int k) {
        int n = positions.length;
        long inf = Long.MAX_VALUE / 4;
        long[] prev = new long[n + 1]; // prev[i]: cheapest split of the first i indexes into the groups so far
        Arrays.fill(prev, inf);
        prev[0] = 0;
        long best = inf;
        int start = 0; // where the cheapest last group begins
        for (int g = 0; g < Math.min(k, n); g++) {
            long[] cur = new long[n + 1];
            Arrays.fill(cur, inf);
            for (int i = 1; i <= n; i++) {
                for (int s = 0; s < i; s++) {
                    if (prev[s] < inf) {
                        long gap = positions[i - 1] - positions[s];
                        long cost = prev[s] + gap * gap + fees[s];
                        if (cost < cur[i]) {
                            cur[i] = cost;
                            start = s;
                        }
                    }
                }
            }
            prev = cur;
            best = Math.min(best, prev[n]);
        }
        return (int) best;
    }
}
