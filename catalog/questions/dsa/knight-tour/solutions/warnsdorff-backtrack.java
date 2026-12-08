class Solution {
    private static final int[] DR = {1, 2, 2, 1, -1, -2, -2, -1};
    private static final int[] DC = {2, 1, -1, -2, -2, -1, 1, 2};

    public int[][] knightTour(int n, int m) {
        int[][] board = new int[n][m];
        board[0][0] = 1;
        if (extend(board, n, m, 0, 0, 2)) return board;
        int[][] none = new int[n][m];
        for (int[] row : none) Arrays.fill(row, -1);
        return none;
    }

    private static boolean isFree(int[][] board, int n, int m, int r, int c) {
        return r >= 0 && r < n && c >= 0 && c < m && board[r][c] == 0;
    }

    private static int openMoves(int[][] board, int n, int m, int r, int c) {
        int count = 0;
        for (int k = 0; k < 8; k++) {
            if (isFree(board, n, m, r + DR[k], c + DC[k])) count++;
        }
        return count;
    }

    private static boolean extend(int[][] board, int n, int m, int r, int c, int step) {
        if (step > n * m) return true;
        List<int[]> options = new ArrayList<>();
        for (int k = 0; k < 8; k++) {
            int nr = r + DR[k], nc = c + DC[k];
            if (isFree(board, n, m, nr, nc)) {
                options.add(new int[]{openMoves(board, n, m, nr, nc), nr, nc});
            }
        }
        options.sort((a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0])
                : a[1] != b[1] ? Integer.compare(a[1], b[1]) : Integer.compare(a[2], b[2]));
        for (int[] opt : options) {
            int nr = opt[1], nc = opt[2];
            board[nr][nc] = step;
            if (extend(board, n, m, nr, nc, step + 1)) return true;
            board[nr][nc] = 0;
        }
        return false;
    }
}
