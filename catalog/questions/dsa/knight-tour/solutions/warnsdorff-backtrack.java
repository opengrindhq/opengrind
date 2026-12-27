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

    // The squares one jump from (r, c) that hold no label yet.
    private static List<int[]> unused(int[][] board, int n, int m, int r, int c) {
        List<int[]> squares = new ArrayList<>();
        for (int k = 0; k < 8; k++) {
            int nr = r + DR[k], nc = c + DC[k];
            if (nr >= 0 && nr < n && nc >= 0 && nc < m && board[nr][nc] == 0) squares.add(new int[]{nr, nc});
        }
        return squares;
    }

    private static boolean extend(int[][] board, int n, int m, int r, int c, int step) {
        int total = n * m;
        if (step > total) return true;
        List<int[]> options = new ArrayList<>();
        for (int[] square : unused(board, n, m, r, c)) {
            int ways = unused(board, n, m, square[0], square[1]).size();
            options.add(new int[]{ways, square[0], square[1]});
        }
        options.sort((a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0])
                : a[1] != b[1] ? Integer.compare(a[1], b[1]) : Integer.compare(a[2], b[2]));
        for (int[] option : options) {
            int nr = option[1], nc = option[2];
            board[nr][nc] = step;
            if (extend(board, n, m, nr, nc, step + 1)) return true;
            board[nr][nc] = 0;
        }
        return false;
    }
}
