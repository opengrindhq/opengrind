import java.util.ArrayList;
import java.util.List;

class Solution {
    public int minimumOperationsToWriteY(int[][] grid) {
        int n = grid.length, mid = n / 2;
        boolean[][] onY = new boolean[n][n];
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                onY[r][c] = (r <= mid && (c == r || c == n - 1 - r)) || (c == mid && r >= mid);
            }
        }
        int best = Integer.MAX_VALUE;
        for (int yValue = 0; yValue < 3; yValue++) {
            for (int otherValue = 0; otherValue < 3; otherValue++) {
                if (yValue == otherValue) continue;
                List<int[]> toChange = new ArrayList<>();
                for (int r = 0; r < n; r++) {
                    for (int c = 0; c < n; c++) {
                        int wanted = onY[r][c] ? yValue : otherValue;
                        if (grid[r][c] != wanted) toChange.add(new int[] {r, c});
                    }
                }
                int cost = toChange.size();
                best = Math.min(best, cost);
            }
        }
        return best;
    }
}
