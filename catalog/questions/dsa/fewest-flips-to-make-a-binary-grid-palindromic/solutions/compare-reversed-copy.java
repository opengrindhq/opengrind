import java.util.ArrayList;
import java.util.List;

class Solution {
    public int minFlips(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        int row_flips = 0;
        for (int r = 0; r < m; r++) {
            int[] row = grid[r];
            int[] row_copy = new int[n];
            for (int i = 0; i < n; i++) row_copy[i] = row[n - 1 - i];
            List<Integer> row_differ = new ArrayList<>();
            for (int i = 0; i < n; i++)
                if (row[i] != row_copy[i]) row_differ.add(i);
            row_flips += row_differ.size() / 2;  // each wrong pair shows up at both of its places
        }
        int col_flips = 0;
        for (int c = 0; c < n; c++) {
            int[] col = new int[m];
            for (int r = 0; r < m; r++) col[r] = grid[r][c];
            int[] col_copy = new int[m];
            for (int i = 0; i < m; i++) col_copy[i] = col[m - 1 - i];
            List<Integer> col_differ = new ArrayList<>();
            for (int i = 0; i < m; i++)
                if (col[i] != col_copy[i]) col_differ.add(i);
            col_flips += col_differ.size() / 2;
        }
        return Math.min(row_flips, col_flips);
    }
}
