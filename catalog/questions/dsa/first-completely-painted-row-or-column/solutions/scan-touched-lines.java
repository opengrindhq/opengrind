class Solution {
    public int firstCompleteIndex(int[] arr, int[][] mat) {
        int m = mat.length, n = mat[0].length;
        int[] rowOf = new int[m * n + 1];
        int[] colOf = new int[m * n + 1];
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                rowOf[mat[r][c]] = r;
                colOf[mat[r][c]] = c;
            }
        }
        boolean[][] painted = new boolean[m][n];
        for (int step = 0; step < arr.length; step++) {
            int r = rowOf[arr[step]], c = colOf[arr[step]];
            painted[r][c] = true;
            // Only the row and column of the new cell can have just become full: check them.
            if (rowFull(painted, r) || colFull(painted, c)) return step;
        }
        return -1;
    }

    private boolean rowFull(boolean[][] painted, int r) {
        for (boolean cell : painted[r]) {
            if (!cell) return false;
        }
        return true;
    }

    private boolean colFull(boolean[][] painted, int c) {
        for (boolean[] row : painted) {
            if (!row[c]) return false;
        }
        return true;
    }
}
