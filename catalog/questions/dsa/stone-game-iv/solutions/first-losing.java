class Solution {
    public boolean winnerSquareGame(int n) {
        boolean[] wins = new boolean[n + 1];
        for (int i = 1; i <= n; i++) {
            boolean win = false;
            for (int s = 1; s * s <= i; s++) {
                int sq = s * s;
                int left = i - sq;
                if (!wins[left]) {
                    win = true;
                    break;
                }
            }
            wins[i] = win;
        }
        return wins[n];
    }
}
