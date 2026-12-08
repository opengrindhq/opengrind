class Solution {
    public int totalNQueens(int n) {
        return place(0, n, new boolean[n], new boolean[2 * n], new boolean[2 * n]);
    }

    private int place(int row, int n, boolean[] cols, boolean[] slash, boolean[] back) {
        if (row == n) {
            return 1;
        }
        int found = 0;
        for (int col = 0; col < n; col++) {
            int up = row + col;
            int down = row - col + n;
            if (cols[col] || slash[up] || back[down]) {
                continue;
            }
            cols[col] = true;
            slash[up] = true;
            back[down] = true;
            found += place(row + 1, n, cols, slash, back);
            cols[col] = false;
            slash[up] = false;
            back[down] = false;
        }
        return found;
    }
}
