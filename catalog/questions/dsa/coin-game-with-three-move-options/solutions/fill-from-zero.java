class Solution {
    public int coinGameWinner(int n, int a, int b) {
        boolean[] win = new boolean[n + 1];
        int[] moves = {1, a, b};
        for (int m = 1; m <= n; m++) {
            for (int move : moves) {
                if (move <= m && !win[m - move]) {
                    win[m] = true;
                    break;
                }
            }
        }
        return win[n] ? 1 : 0;
    }
}
