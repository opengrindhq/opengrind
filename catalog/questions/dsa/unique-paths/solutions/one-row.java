import java.util.Arrays;

class Solution {
    public int uniquePaths(int m, int n) {
        // row holds one row of the table: the top row first, one route into each cell.
        int[] row = new int[n];
        Arrays.fill(row, 1);
        for (int r = 1; r < m; r++) {
            for (int c = 1; c < n; c++) {
                int above = row[c];  // not yet written this pass: still the row above's count
                int left = row[c - 1];  // already written this pass: this row's count
                row[c] = above + left;
            }
        }
        return row[n - 1];
    }
}
