class Solution {
    static final long MOD = 1000000007L;
    static final long INF = Long.MAX_VALUE / 4;

    public int[] minCostSplit(String s, String[] words, int[] costs) {
        long[] answer = cheapestFrom(0, s, words, costs);
        if (answer[0] == INF) return new int[]{-1, 0};
        return new int[]{(int) answer[0], (int) answer[1]};
    }

    // The lowest cost of splitting s from start on, and how many splits reach it.
    private long[] cheapestFrom(int start, String s, String[] words, int[] costs) {
        if (start == s.length()) return new long[]{0, 1};
        long best = INF;
        long ways = 0;
        for (int w = 0; w < words.length; w++) {
            if (!s.startsWith(words[w], start)) continue;
            int end = start + words[w].length();
            long[] found = cheapestFrom(end, s, words, costs);
            long rest = found[0];
            long restWays = found[1];
            if (rest == INF) continue;
            long total = costs[w] + rest;
            if (total < best) {
                best = total;
                ways = restWays;
            } else if (total == best) {
                ways = (ways + restWays) % MOD;
            }
        }
        return new long[]{best, ways};
    }
}
