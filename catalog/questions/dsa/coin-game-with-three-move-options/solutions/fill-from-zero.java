class Solution {
    public int coinGameWinner(int n, int a, int b) {
        // wins[pile] says whether the player to move wins. With 0 coins there is no move, so that is a loss.
        boolean[] wins = new boolean[n + 1];
        int[] moves = {1, a, b};
        for (int pile = 1; pile <= n; pile++) {
            boolean win = false;
            for (int move : moves) {
                int left = pile - move;
                if (left >= 0 && !wins[left]) {
                    win = true;
                    break;
                }
            }
            wins[pile] = win;
        }
        return wins[n] ? 1 : 0;
    }
}
