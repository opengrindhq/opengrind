import java.util.HashSet;
import java.util.Set;

class Solution {
    private int rows, cols;
    private int[][] grid;

    public int getMaximumGold(int[][] grid) {
        this.grid = grid;
        rows = grid.length;
        cols = grid[0].length;
        int answer = 0;
        for (int row = 0; row < rows; row++) {
            for (int col = 0; col < cols; col++) {
                if (grid[row][col] > 0) {
                    Set<Integer> seen = new HashSet<>();
                    seen.add(row * cols + col);
                    int total = bestFrom(row, col, grid[row][col], seen);
                    int before = answer;
                    answer = Math.max(before, total);
                }
            }
        }
        return answer;
    }

    // The most gold a walk can collect from (r, c) onward, given the cells already used.
    // A cell is kept in the set as one number, r * cols + c.
    private int bestFrom(int r, int c, int gold, Set<Integer> seen) {
        int best = 0;
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        for (int d = 0; d < 4; d++) {
            int nr = r + dr[d], nc = c + dc[d];
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] > 0 && !seen.contains(nr * cols + nc)) {
                Set<Integer> copy = new HashSet<>(seen);
                copy.add(nr * cols + nc);
                best = Math.max(best, bestFrom(nr, nc, grid[nr][nc], copy));
            }
        }
        return gold + best;
    }
}
