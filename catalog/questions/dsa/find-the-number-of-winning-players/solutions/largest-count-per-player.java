class Solution {
    public int winningPlayerCount(int n, int[][] pick) {
        int[][] counts = new int[n][11];
        for (int[] p : pick) {
            int player = p[0], color = p[1];
            int held = counts[player][color] + 1;
            counts[player][color] = held;
        }
        int winners = 0;
        for (int i = 0; i < n; i++) {
            int best = 0;
            for (int color = 0; color <= 10; color++) {
                best = Math.max(best, counts[i][color]);
            }
            // A player wins when they hold more balls of one color than their own number.
            if (best > i) {
                winners++;
            }
        }
        return winners;
    }
}
