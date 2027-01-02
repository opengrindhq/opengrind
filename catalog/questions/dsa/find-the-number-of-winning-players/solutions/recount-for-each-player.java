class Solution {
    public int winningPlayerCount(int n, int[][] pick) {
        int winners = 0;
        for (int i = 0; i < n; i++) {
            int[] held = new int[11]; // how many balls of each color player i holds
            for (int[] p : pick) {
                int player = p[0], color = p[1];
                if (player == i) {
                    held[color]++;
                }
            }
            int best = 0;
            for (int count : held) {
                best = Math.max(best, count);
            }
            if (best > i) {
                winners++;
            }
        }
        return winners;
    }
}
