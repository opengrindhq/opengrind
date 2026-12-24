class Solution {
    public void gameOfLife(int[][] board) {
        int rows = board.length, cols = board[0].length;
        int[][] old = new int[rows][];  // every count reads this copy, and nothing writes to it
        for (int r = 0; r < rows; r++) old[r] = board[r].clone();
        for (int r = 0; r < rows; r++) {
            int top = Math.max(r - 1, 0), bottom = Math.min(r + 1, rows - 1);
            for (int c = 0; c < cols; c++) {
                int left = Math.max(c - 1, 0), right = Math.min(c + 1, cols - 1);
                int live = 0;
                for (int rr = top; rr <= bottom; rr++)
                    for (int cc = left; cc <= right; cc++)
                        if (rr != r || cc != c) live += old[rr][cc];
                int alive = old[r][c];
                if (live == 3 || (alive == 1 && live == 2)) board[r][c] = 1;
                else board[r][c] = 0;
            }
        }
    }
}
