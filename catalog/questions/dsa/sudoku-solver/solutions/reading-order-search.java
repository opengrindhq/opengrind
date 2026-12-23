class Solution {
    private List<int[]> blanks;

    public void solveSudoku(char[][] board) {
        blanks = new ArrayList<>();
        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++)
                if (board[r][c] == '.') blanks.add(new int[]{r, c});
        fill(board, 0);
    }

    private boolean fill(char[][] board, int k) {
        if (k == blanks.size()) return true;
        int r = blanks.get(k)[0], c = blanks.get(k)[1];
        int top = 3 * (r / 3), left = 3 * (c / 3);  // the corner of its box
        Set<Character> used = new HashSet<>();
        for (int i = 0; i < 9; i++) {
            used.add(board[r][i]);
            used.add(board[i][c]);
            used.add(board[top + i / 3][left + i % 3]);
        }
        List<Character> options = new ArrayList<>();
        for (char d = '1'; d <= '9'; d++)
            if (!used.contains(d)) options.add(d);
        for (char d : options) {
            board[r][c] = d;
            if (fill(board, k + 1)) return true;
        }
        // Every digit that fits here has failed: leave it blank and go back.
        board[r][c] = '.';
        return false;
    }
}
