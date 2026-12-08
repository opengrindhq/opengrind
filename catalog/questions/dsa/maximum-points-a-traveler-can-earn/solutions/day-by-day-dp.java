class Solution {
    public int maxScore(int n, int k, int[][] stayScore, int[][] travelScore) {
        // best[c]: most points so far, with the traveler in city c at the start of the next day.
        long[] best = new long[n];
        for (int i = 0; i < k; i++) {
            long[] next = new long[n];
            for (int c = 0; c < n; c++) {
                // Arriving in c: the best total from any city plus the move. A move to the same city is worth 0,
                // so it never beats staying and can stay in the loop.
                long arrive = Long.MIN_VALUE;
                for (int p = 0; p < n; p++) {
                    arrive = Math.max(arrive, best[p] + travelScore[p][c]);
                }
                next[c] = Math.max(arrive, best[c] + stayScore[i][c]);
            }
            best = next;
        }
        long answer = Long.MIN_VALUE;
        for (long value : best) answer = Math.max(answer, value);
        return (int) answer;
    }
}
