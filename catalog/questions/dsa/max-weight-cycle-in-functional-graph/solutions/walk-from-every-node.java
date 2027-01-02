class Solution {
    public int maxCycleWeight(int[] target, int[] weight) {
        int n = target.length;
        long best = Long.MIN_VALUE;
        for (int start = 0; start < n; start++) {
            long total = 0;
            int node = start;
            // A cycle has at most n edges, so n steps are enough to come back.
            for (int steps = 1; steps <= n; steps++) {
                total += weight[node];
                node = target[node];
                if (node == start) {
                    best = Math.max(best, total);
                    break;
                }
            }
        }
        return (int) best;
    }
}
