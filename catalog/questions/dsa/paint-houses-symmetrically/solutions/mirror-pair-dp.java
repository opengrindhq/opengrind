class Solution {
    // The six ways to colour a pair: {colour of the left house, colour of the right house}, never the same.
    private static final int[][] WAYS = {{0, 1}, {0, 2}, {1, 0}, {1, 2}, {2, 0}, {2, 1}};

    public long minCost(int n, int[][] cost) {
        // best[way]: the least total so far when the newest pair is coloured that way. Start with the outer pair.
        long[] best = new long[6];
        for (int way = 0; way < 6; way++) best[way] = cost[0][WAYS[way][0]] + cost[n - 1][WAYS[way][1]];
        for (int i = 1; i < n / 2; i++) {
            int j = n - 1 - i;
            long[] previous = best;
            best = new long[6];
            for (int way = 0; way < 6; way++) {
                int left = WAYS[way][0], right = WAYS[way][1];
                int paint = cost[i][left] + cost[j][right];
                // House i - 1 can't share house i's colour, and house j + 1 can't share house j's.
                long cheapest = Long.MAX_VALUE;
                for (int w = 0; w < 6; w++)
                    if (WAYS[w][0] != left && WAYS[w][1] != right) cheapest = Math.min(cheapest, previous[w]);
                long total = paint + cheapest;
                best[way] = total;
            }
        }
        long answer = Long.MAX_VALUE;
        for (long total : best) answer = Math.min(answer, total);
        return answer;
    }
}
