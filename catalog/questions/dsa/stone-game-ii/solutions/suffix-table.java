class Solution {
    public int stoneGameIi(int[] piles) {
        int n = piles.length;
        int[] rest = new int[n + 1];
        for (int i = n - 1; i >= 0; i--) rest[i] = rest[i + 1] + piles[i];
        int[][] best = new int[n + 1][n + 2];
        for (int i = n - 1; i >= 0; i--) {
            for (int m = 1; m <= n; m++) {
                int top = 0;
                for (int x = 1; x <= Math.min(2 * m, n - i); x++) {
                    top = Math.max(top, rest[i] - best[i + x][Math.max(m, x)]);
                }
                best[i][m] = top;
            }
        }
        return best[0][1];
    }
}
