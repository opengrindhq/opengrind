class Solution {
    // The smallest raise that makes x contain every bit of mask.
    private long costTo(long x, long mask) {
        if ((x & mask) == mask) return 0;
        for (int p = 0; p < 31; p++) {
            if (((x >> p) & 1) == 1) continue; // already a one, so it can't turn on
            long high = mask >> (p + 1);
            if (((x >> (p + 1)) & high) != high) continue; // a bit further left is missing
            // Keep x above p, turn p on, and copy mask below it.
            long y = ((x >> (p + 1)) << (p + 1)) | (1L << p) | (mask & ((1L << p) - 1));
            long cost = y - x;
            return cost;
        }
        return 0;
    }

    public int maxBudgetedAnd(int[] capacities, int deploymentSize, int budget) {
        long answer = 0;
        for (int bit = 30; bit >= 0; bit--) {
            long candidate = answer | (1L << bit);
            long[] costs = new long[capacities.length];
            for (int i = 0; i < capacities.length; i++) costs[i] = costTo(capacities[i], candidate);
            Arrays.sort(costs);
            long total = 0;
            for (int i = 0; i < deploymentSize; i++) total += costs[i];
            if (total <= budget) answer = candidate;
        }
        return (int) answer;
    }
}
