class Solution {
    public int findPaths(int m, int n, int maxMove, int startRow, int startColumn) {
        final long MOD = 1_000_000_007L;
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        long[][] ways = new long[m][n];
        ways[startRow][startColumn] = 1;
        long out = 0;
        for (int step = 0; step < maxMove; step++) {
            long[][] nxt = new long[m][n];
            for (int r = 0; r < m; r++) {
                for (int c = 0; c < n; c++) {
                    long w = ways[r][c];
                    if (w == 0) continue;
                    for (int k = 0; k < 4; k++) {
                        int nr = r + dr[k], nc = c + dc[k];
                        if (nr >= 0 && nr < m && nc >= 0 && nc < n)
                            nxt[nr][nc] = (nxt[nr][nc] + w) % MOD;
                        else
                            out = (out + w) % MOD;
                    }
                }
            }
            ways = nxt;
        }
        return (int) out;
    }
}
