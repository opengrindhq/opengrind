class Solution {
    public int minPartitionCost(int[] positions, int[] fees, int k) {
        int n = positions.length;
        long inf = Long.MAX_VALUE / 4;
        long[] prev = new long[n + 1];
        Arrays.fill(prev, inf);
        prev[0] = 0;
        long best = inf;
        int layers = Math.min(k, n);
        // Lines have strictly decreasing slopes. Lines before `head` are never the minimum again.
        long[] slopes = new long[n];
        long[] icepts = new long[n];
        for (int g = 0; g < layers; g++) {
            long[] cur = new long[n + 1];
            Arrays.fill(cur, inf);
            int size = 0, head = 0;
            for (int i = 1; i <= n; i++) {
                int s = i - 1;
                if (prev[s] < inf) {
                    long slope = -2L * positions[s];
                    long icept = prev[s] + fees[s] + (long) positions[s] * positions[s];
                    boolean keep = true;
                    if (size > head && slopes[size - 1] == slope) {
                        if (icepts[size - 1] <= icept) keep = false;
                        else size--;
                    }
                    if (keep) {
                        while (size - head >= 2 && useless(slopes[size - 2], icepts[size - 2],
                                                           slopes[size - 1], icepts[size - 1], slope, icept)) {
                            size--;
                        }
                        slopes[size] = slope;
                        icepts[size] = icept;
                        size++;
                    }
                }
                if (size > head) {
                    long x = positions[i - 1];
                    while (size - head >= 2
                            && slopes[head + 1] * x + icepts[head + 1] <= slopes[head] * x + icepts[head]) {
                        head++;
                    }
                    cur[i] = slopes[head] * x + icepts[head] + x * x;
                }
            }
            prev = cur;
            best = Math.min(best, prev[n]);
        }
        return (int) best;
    }

    private boolean useless(long m1, long c1, long m2, long c2, long m3, long c3) {
        return (c3 - c1) * (m1 - m2) <= (c2 - c1) * (m1 - m3);
    }
}
