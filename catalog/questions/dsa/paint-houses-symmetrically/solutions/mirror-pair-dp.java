class Solution {
    public long minCost(int n, int[][] cost) {
        // State a * 3 + b: colour a on the left house of the pair, colour b on the right house, a != b.
        final long INF = Long.MAX_VALUE / 4;
        long[] best = new long[9];
        Arrays.fill(best, INF);
        for (int a = 0; a < 3; a++)
            for (int b = 0; b < 3; b++)
                if (a != b) best[a * 3 + b] = cost[0][a] + cost[n - 1][b];
        for (int i = 1; i < n / 2; i++) {
            int j = n - 1 - i;
            long[] next = new long[9];
            Arrays.fill(next, INF);
            for (int a = 0; a < 3; a++)
                for (int b = 0; b < 3; b++) {
                    if (a == b) continue;
                    long cheapest = INF;
                    for (int pa = 0; pa < 3; pa++)
                        for (int pb = 0; pb < 3; pb++)
                            if (pa != pb && pa != a && pb != b) cheapest = Math.min(cheapest, best[pa * 3 + pb]);
                    next[a * 3 + b] = cheapest + cost[i][a] + cost[j][b];
                }
            best = next;
        }
        long answer = INF;
        for (int a = 0; a < 3; a++)
            for (int b = 0; b < 3; b++)
                if (a != b) answer = Math.min(answer, best[a * 3 + b]);
        return answer;
    }
}
