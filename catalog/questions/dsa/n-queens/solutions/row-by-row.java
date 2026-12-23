class Solution {
    public List<List<String>> solveNQueens(int n) {
        List<List<String>> boards = new ArrayList<>();
        place(0, n, new int[n], new boolean[n], new boolean[2 * n], new boolean[2 * n], boards);
        return boards;
    }

    private void place(int row, int n, int[] columns, boolean[] usedCols, boolean[] usedDiag,
                       boolean[] usedAnti, List<List<String>> boards) {
        if (row == n) {
            List<String> board = new ArrayList<>();
            for (int c : columns) {
                char[] line = new char[n];
                Arrays.fill(line, '.');
                line[c] = 'Q';
                board.add(new String(line));
            }
            boards.add(board);
            return;
        }
        for (int col = 0; col < n; col++) {
            int diag = row - col + n - 1;
            int anti = row + col;
            if (usedCols[col] || usedDiag[diag] || usedAnti[anti]) continue;
            columns[row] = col;
            usedCols[col] = usedDiag[diag] = usedAnti[anti] = true;
            place(row + 1, n, columns, usedCols, usedDiag, usedAnti, boards);
            usedCols[col] = usedDiag[diag] = usedAnti[anti] = false;
        }
    }
}
