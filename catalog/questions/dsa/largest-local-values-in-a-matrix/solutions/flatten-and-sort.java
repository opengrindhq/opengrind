import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Solution {
    public int[][] largestLocal(int[][] grid) {
        int n = grid.length;
        int[][] res = new int[n - 2][n - 2];
        for (int r = 0; r < n - 2; r++) {
            for (int c = 0; c < n - 2; c++) {
                List<Integer> cells = new ArrayList<>();
                for (int dr = 0; dr < 3; dr++) {
                    for (int dc = 0; dc < 3; dc++) {
                        cells.add(grid[r + dr][c + dc]);
                    }
                }
                Collections.sort(cells);
                res[r][c] = cells.get(cells.size() - 1);
            }
        }
        return res;
    }
}
