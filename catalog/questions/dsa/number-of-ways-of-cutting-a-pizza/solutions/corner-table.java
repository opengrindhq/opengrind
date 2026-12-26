class Solution {
    // Apples in rows [r1, r2) and columns [c1, c2), from four boxes of prefix.
    private static int apples(int[][] prefix, int r1, int c1, int r2, int c2) {
        return prefix[r2][c2] - prefix[r1][c2] - prefix[r2][c1] + prefix[r1][c1];
    }

    public int ways(String[] pizza, int k) {
        final long MOD = 1000000007L;
        int rows = pizza.length, cols = pizza[0].length();
        // prefix[r][c] counts the apples in rows [0, r) and columns [0, c).
        int[][] prefix = new int[rows + 1][cols + 1];
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                prefix[r + 1][c + 1] = prefix[r][c + 1] + prefix[r + 1][c] - prefix[r][c]
                        + (pizza[r].charAt(c) == 'A' ? 1 : 0);
        // dp[p][r][c]: ways to cut the piece from row r, column c down to the bottom-right corner into p pieces.
        long[][][] dp = new long[k + 1][rows][cols];
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++) {
                int held = apples(prefix, r, c, rows, cols);
                dp[1][r][c] = held > 0 ? 1 : 0;
            }
        for (int p = 2; p <= k; p++)
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++) {
                    long below = 0;  // ways that start with a horizontal cut
                    for (int x = r + 1; x < rows; x++)
                        if (apples(prefix, r, c, x, cols) > 0) below += dp[p - 1][x][c];
                    long beside = 0;  // ways that start with a vertical cut
                    for (int y = c + 1; y < cols; y++)
                        if (apples(prefix, r, c, rows, y) > 0) beside += dp[p - 1][r][y];
                    long total = below + beside;
                    dp[p][r][c] = total % MOD;
                }
        return (int) dp[k][0][0];
    }
}
