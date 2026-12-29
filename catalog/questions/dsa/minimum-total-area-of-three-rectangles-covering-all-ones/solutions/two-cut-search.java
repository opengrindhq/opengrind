class Solution {
    private int[][] rowp;
    private int[][] colp;

    public int minimumSum(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        rowp = new int[rows][cols + 1];
        colp = new int[cols][rows + 1];
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) rowp[r][c + 1] = rowp[r][c] + grid[r][c];
        }
        for (int c = 0; c < cols; c++) {
            for (int r = 0; r < rows; r++) colp[c][r + 1] = colp[c][r] + grid[r][c];
        }
        int best = 3 * rows * cols;
        // Both cuts run the same way: three strips.
        for (int a = 1; a < rows; a++) {
            for (int b = a + 1; b < rows; b++) {
                int first = box(0, a, 0, cols);
                int second = box(a, b, 0, cols);
                int third = box(b, rows, 0, cols);
                int rowStrips = first + second + third;
                best = Math.min(best, rowStrips);
            }
        }
        for (int i = 1; i < cols; i++) {
            for (int j = i + 1; j < cols; j++) {
                int leftPart = box(0, rows, 0, i);
                int midPart = box(0, rows, i, j);
                int rightPart = box(0, rows, j, cols);
                int columnStrips = leftPart + midPart + rightPart;
                best = Math.min(best, columnStrips);
            }
        }
        // One straight cut, and one side of it cut again the other way: a whole side and two quarters.
        for (int r = 1; r < rows; r++) {
            int top = box(0, r, 0, cols), bottom = box(r, rows, 0, cols);
            for (int c = 1; c < cols; c++) {
                int topLeft = box(0, r, 0, c), topRight = box(0, r, c, cols);
                int bottomLeft = box(r, rows, 0, c), bottomRight = box(r, rows, c, cols);
                int left = box(0, rows, 0, c), right = box(0, rows, c, cols);
                int keepTop = top + bottomLeft + bottomRight;
                int keepBottom = bottom + topLeft + topRight;
                int keepLeft = left + topRight + bottomRight;
                int keepRight = right + topLeft + bottomLeft;
                best = Math.min(best, Math.min(Math.min(keepTop, keepBottom), Math.min(keepLeft, keepRight)));
            }
        }
        return best;
    }

    // Area of the smallest rectangle holding every 1 in rows r1..r2-1 and columns c1..c2-1; 0 if none.
    private int box(int r1, int r2, int c1, int c2) {
        int top = -1, bottom = -1, left = -1, right = -1;
        for (int r = r1; r < r2; r++) {
            if (rowp[r][c2] - rowp[r][c1] > 0) {
                if (top < 0) top = r;
                bottom = r;
            }
        }
        if (top < 0) return 0;
        for (int c = c1; c < c2; c++) {
            if (colp[c][r2] - colp[c][r1] > 0) {
                if (left < 0) left = c;
                right = c;
            }
        }
        return (bottom - top + 1) * (right - left + 1);
    }
}
