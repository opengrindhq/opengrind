class TicTacToe {
    private final int n;
    private final int[][] board;

    public TicTacToe(int n) {
        this.n = n;
        board = new int[n][n];
    }

    public int move(int row, int col, int player) {
        board[row][col] = player;
        int[][] lines = new int[2 * n + 2][n];
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                lines[i][j] = board[i][j];
                lines[n + i][j] = board[j][i];
            }
            lines[2 * n][i] = board[i][i];
            lines[2 * n + 1][i] = board[i][n - 1 - i];
        }
        for (int[] line : lines) {
            boolean full = line[0] != 0;
            for (int x : line) full = full && x == line[0];
            if (full) return line[0];
        }
        return 0;
    }
}
