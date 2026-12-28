class Solution {
    private int[] moves;

    public int coinGameWinner(int n, int a, int b) {
        moves = new int[] {1, a, b};
        return wins(n) ? 1 : 0;
    }

    // Does the player to move win from this many coins?
    private boolean wins(int pile) {
        for (int move : moves) {
            int left = pile - move;
            if (left >= 0) {
                boolean theirs = wins(left);  // does the other player win from what is left?
                boolean good = !theirs;
                if (good) return true;
            }
        }
        return false;
    }
}
