class Solution {
    public int movesToChessboard(int[][] board) {
        int n = board.length;
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                if ((board[i][j] ^ board[i][0] ^ board[0][j] ^ board[0][0]) != 0) return -1;
        int[] column0 = new int[n];
        for (int i = 0; i < n; i++) column0[i] = board[i][0];
        int rows = lineMoves(column0, n), cols = lineMoves(board[0], n);
        if (rows < 0 || cols < 0) return -1;
        return rows + cols;
    }

    private int lineMoves(int[] values, int n) {
        int ones = 0, mismatch0 = 0;
        for (int i = 0; i < n; i++) {
            ones += values[i];
            if (values[i] != i % 2) mismatch0++;
        }
        if (n % 2 == 0) {
            if (ones != n / 2) return -1;
            return Math.min(mismatch0, n - mismatch0) / 2;
        }
        if (ones == n / 2) return mismatch0 / 2;
        if (ones == (n + 1) / 2) return (n - mismatch0) / 2;
        return -1;
    }
}
