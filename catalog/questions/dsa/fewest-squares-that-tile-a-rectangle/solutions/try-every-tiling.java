class Solution {
    private int best;

    public int tilingRectangle(int n, int m) {
        int[][] empty = new int[n][m]; // the last row is the lowest, and 0 is an empty cell
        best = n * m + 1;
        search(n, m, empty, 0);
        return best;
    }

    private void search(int n, int m, int[][] board, int count) {
        int r = n - 1;
        int c = 0;
        while (r >= 0 && board[r][c] != 0) {
            c++;
            if (c == m) {
                c = 0;
                r--;
            }
        }
        if (r < 0) {
            best = Math.min(best, count);
            return;
        }
        int run = 0;
        while (c + run < m && board[r][c + run] == 0) {
            run++;
        }
        for (int side = Math.min(run, r + 1); side >= 1; side--) {
            int[][] after = new int[n][];
            for (int i = 0; i < n; i++) after[i] = board[i].clone();
            for (int i = r - side + 1; i <= r; i++) {
                for (int j = c; j < c + side; j++) after[i][j] = count + 1;
            }
            search(n, m, after, count + 1);
        }
    }
}
