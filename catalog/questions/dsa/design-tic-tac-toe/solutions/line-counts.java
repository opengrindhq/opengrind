class TicTacToe {
    private final int n;
    private final int[][] rows = new int[3][];
    private final int[][] cols = new int[3][];
    private final int[] diag = new int[3];
    private final int[] anti = new int[3];

    public TicTacToe(int n) {
        this.n = n;
        for (int p = 1; p <= 2; p++) {
            rows[p] = new int[n];
            cols[p] = new int[n];
        }
    }

    public int move(int row, int col, int player) {
        rows[player][row]++;
        cols[player][col]++;
        if (row == col) diag[player]++;
        if (row + col == n - 1) anti[player]++;
        if (rows[player][row] == n || cols[player][col] == n || diag[player] == n || anti[player] == n) {
            return player;
        }
        return 0;
    }
}
