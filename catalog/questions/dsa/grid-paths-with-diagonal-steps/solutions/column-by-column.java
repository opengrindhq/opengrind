class Solution {
    public int[] countPaths(int w, int h, int a, int b) {
        final long mod = 1000000007L;
        // ways[x][y]: paths from (0, 0) to (x, y)
        long[][] ways = new long[w][h];
        ways[0][0] = 1;
        for (int x = 1; x < w; x++) {
            for (int y = 0; y < h; y++) {
                long fromBelow = y > 0 ? ways[x - 1][y - 1] : 0;
                long fromSame = ways[x - 1][y];
                long fromAbove = y + 1 < h ? ways[x - 1][y + 1] : 0;
                ways[x][y] = (fromBelow + fromSame + fromAbove) % mod;
            }
        }
        // back[col][row]: paths from (col, row) to (w - 1, 0)
        long[][] back = new long[w][h];
        back[w - 1][0] = 1;
        for (int col = w - 2; col >= 0; col--) {
            for (int row = 0; row < h; row++) {
                long toBelow = row > 0 ? back[col + 1][row - 1] : 0;
                long toSame = back[col + 1][row];
                long toAbove = row + 1 < h ? back[col + 1][row + 1] : 0;
                back[col][row] = (toBelow + toSame + toAbove) % mod;
            }
        }
        long arriving = ways[a][b];
        long leaving = back[a][b];
        long through = arriving * leaving % mod;  // any way in joins any way out
        return new int[]{(int) ways[w - 1][0], (int) through};
    }
}
