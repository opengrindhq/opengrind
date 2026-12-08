class Solution {
    private static int splitBest(int[][] br, int[][] tl) {
        int n = br.length;
        int[] top = new int[n + 1];
        int[] bottom = new int[n + 1];
        for (int r = 1; r <= n; r++) {
            int mx = 0;
            for (int v : br[r - 1]) mx = Math.max(mx, v);
            top[r] = Math.max(top[r - 1], mx);
        }
        for (int r = n - 1; r >= 0; r--) {
            int mx = 0;
            for (int v : tl[r]) mx = Math.max(mx, v);
            bottom[r] = Math.max(bottom[r + 1], mx);
        }
        int best = 0;
        for (int r = 1; r < n; r++) best = Math.max(best, Math.min(top[r], bottom[r]));
        return best;
    }

    public int largestSquarePair(boolean[][] grid) {
        int n = grid.length, m = grid[0].length;
        int[][] br = new int[n][m];
        int[][] tl = new int[n][m];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
                if (grid[i][j]) {
                    int up = i > 0 ? br[i - 1][j] : 0;
                    int left = j > 0 ? br[i][j - 1] : 0;
                    int diag = i > 0 && j > 0 ? br[i - 1][j - 1] : 0;
                    br[i][j] = Math.min(up, Math.min(left, diag)) + 1;
                }
        for (int i = n - 1; i >= 0; i--)
            for (int j = m - 1; j >= 0; j--)
                if (grid[i][j]) {
                    int down = i + 1 < n ? tl[i + 1][j] : 0;
                    int right = j + 1 < m ? tl[i][j + 1] : 0;
                    int diag = i + 1 < n && j + 1 < m ? tl[i + 1][j + 1] : 0;
                    tl[i][j] = Math.min(down, Math.min(right, diag)) + 1;
                }
        int[][] brT = new int[m][n];
        int[][] tlT = new int[m][n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++) {
                brT[j][i] = br[i][j];
                tlT[j][i] = tl[i][j];
            }
        return Math.max(splitBest(br, tl), splitBest(brT, tlT));
    }
}
