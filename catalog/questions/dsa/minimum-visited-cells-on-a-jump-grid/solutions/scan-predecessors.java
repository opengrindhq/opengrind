import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

class Solution {
    public int minimumVisitedCells(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        final int INF = Integer.MAX_VALUE;
        int[][] cells = new int[m][n];
        for (int[] row : cells) Arrays.fill(row, INF);
        cells[0][0] = 1;
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                if (i == 0 && j == 0) continue;
                // Only cells in the same row to the left or the same column above can jump here.
                List<int[]> sources = new ArrayList<>();
                for (int k = 0; k < j; k++) if (k + grid[i][k] >= j) sources.add(new int[]{i, k});
                for (int k = 0; k < i; k++) if (k + grid[k][j] >= i) sources.add(new int[]{k, j});
                int before = INF;
                for (int[] source : sources) before = Math.min(before, cells[source[0]][source[1]]);
                if (before != INF) cells[i][j] = before + 1;
            }
        }
        return cells[m - 1][n - 1] != INF ? cells[m - 1][n - 1] : -1;
    }
}
