class Solution {
    public boolean winnerSquareGame(int n) {
        boolean[] wins = new boolean[n + 1];
        for (int i = 1; i <= n; i++) {
            for (int s = 1; s * s <= i; s++) {
                if (!wins[i - s * s]) {
                    wins[i] = true;
                    break;
                }
            }
        }
        return wins[n];
    }
}
