class Solution {
    public int[][] candyCrush(int[][] board) {
        int m = board.length, n = board[0].length;
        int[][] grid = new int[m][];
        for (int i = 0; i < m; i++) grid[i] = board[i].clone();
        while (true) {
            boolean[][] marked = new boolean[m][n];
            boolean any = false;
            for (int i = 0; i < m; i++) {
                for (int j = 0; j < n; j++) {
                    int v = grid[i][j];
                    if (v == 0) continue;
                    if (j + 2 < n && grid[i][j + 1] == v && grid[i][j + 2] == v) {
                        marked[i][j] = marked[i][j + 1] = marked[i][j + 2] = true;
                        any = true;
                    }
                    if (i + 2 < m && grid[i + 1][j] == v && grid[i + 2][j] == v) {
                        marked[i][j] = marked[i + 1][j] = marked[i + 2][j] = true;
                        any = true;
                    }
                }
            }
            if (!any) return grid;
            for (int i = 0; i < m; i++)
                for (int j = 0; j < n; j++)
                    if (marked[i][j]) grid[i][j] = 0;
            // Pack each column's candies to the bottom, reading from the bottom up.
            for (int j = 0; j < n; j++) {
                int write = m - 1;
                for (int i = m - 1; i >= 0; i--) {
                    if (grid[i][j] != 0) {
                        grid[write][j] = grid[i][j];
                        write--;
                    }
                }
                for (int i = write; i >= 0; i--) grid[i][j] = 0;
            }
        }
    }
}
