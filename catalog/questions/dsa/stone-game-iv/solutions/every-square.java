class Solution {
    public boolean winnerSquareGame(int n) {
        boolean[] wins = new boolean[n + 1];
        for (int i = 1; i <= n; i++) {
            // Tries every number of stones from 1 to i, and keeps the ones that are perfect squares.
            boolean win = false;
            for (int k = 1; k <= i; k++) {
                int root = (int) Math.sqrt(k);
                if (root * root == k) {
                    int left = i - k;
                    if (!wins[left]) {
                        win = true;
                    }
                }
            }
            wins[i] = win;
        }
        return wins[n];
    }
}
