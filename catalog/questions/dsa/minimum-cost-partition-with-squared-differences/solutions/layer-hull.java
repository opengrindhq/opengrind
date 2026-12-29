class Solution {
    // A last group from s to a position x costs slopes[s] * x + icepts[s], plus x * x.
    private long[] slopes;
    private long[] icepts;

    public int minPartitionCost(int[] positions, int[] fees, int k) {
        int n = positions.length;
        long inf = Long.MAX_VALUE / 4;
        long[] prev = new long[n + 1]; // prev[i]: cheapest split of the first i indexes into the groups so far
        Arrays.fill(prev, inf);
        prev[0] = 0;
        long best = inf;
        slopes = new long[n];
        icepts = new long[n];
        for (int s = 0; s < n; s++) slopes[s] = -2L * positions[s];
        for (int g = 0; g < Math.min(k, n); g++) {
            long[] cur = new long[n + 1];
            Arrays.fill(cur, inf);
            int[] starts = new int[n]; // starts still worth keeping, in the order they take the lead
            int size = 0;
            int head = 0; // starts before head have been passed for good
            for (int i = 1; i <= n; i++) {
                int s = i - 1;
                if (prev[s] < inf) {
                    icepts[s] = prev[s] + fees[s] + (long) positions[s] * positions[s];
                    boolean keep = true;
                    if (size > head && slopes[starts[size - 1]] == slopes[s]) {
                        // Equal positions give parallel lines: only the lower one matters.
                        if (icepts[starts[size - 1]] <= icepts[s]) keep = false;
                        else size--;
                    }
                    if (keep) {
                        while (size - head >= 2 && useless(starts[size - 2], starts[size - 1], s)) size--;
                        starts[size++] = s;
                    }
                }
                if (size > head) {
                    long x = positions[i - 1];
                    while (size - head >= 2
                            && slopes[starts[head + 1]] * x + icepts[starts[head + 1]]
                                    <= slopes[starts[head]] * x + icepts[starts[head]]) {
                        head++;
                    }
                    int start = starts[head];
                    cur[i] = slopes[start] * x + icepts[start] + x * x;
                }
            }
            prev = cur;
            best = Math.min(best, prev[n]);
        }
        return (int) best;
    }

    // Line b is never the lowest when line c passes under line a no later than b does.
    private boolean useless(int a, int b, int c) {
        return (icepts[c] - icepts[a]) * (slopes[a] - slopes[b]) <= (icepts[b] - icepts[a]) * (slopes[a] - slopes[c]);
    }
}
