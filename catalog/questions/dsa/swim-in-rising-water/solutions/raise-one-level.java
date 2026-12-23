import java.util.ArrayDeque;
import java.util.Deque;

class Solution {
    public int swimInWater(int[][] grid) {
        int n = grid.length;
        int[][] steps = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        for (int t = 0; t < n * n; t++) {
            if (grid[0][0] > t) {
                continue;
            }
            boolean[][] seen = new boolean[n][n];
            seen[0][0] = true;
            Deque<int[]> queue = new ArrayDeque<>();
            queue.add(new int[] {0, 0});
            while (!queue.isEmpty()) {
                int[] cell = queue.poll();
                int r = cell[0], c = cell[1];
                if (r == n - 1 && c == n - 1) {
                    return t;
                }
                for (int[] s : steps) {
                    int nr = r + s[0], nc = c + s[1];
                    if (nr >= 0 && nr < n && nc >= 0 && nc < n && !seen[nr][nc] && grid[nr][nc] <= t) {
                        seen[nr][nc] = true;
                        queue.add(new int[] {nr, nc});
                    }
                }
            }
        }
        return -1;
    }
}
