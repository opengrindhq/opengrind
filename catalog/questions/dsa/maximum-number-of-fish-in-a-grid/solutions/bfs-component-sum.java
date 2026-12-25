import java.util.ArrayDeque;
import java.util.Queue;

class Solution {
    public int findMaxFish(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        boolean[][] visited = new boolean[m][n];
        int[][] dirs = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        int best = 0;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                boolean fresh = grid[r][c] > 0 && !visited[r][c]; // water that no walk has reached yet
                if (!fresh) continue;
                visited[r][c] = true;
                Queue<int[]> waiting = new ArrayDeque<>();
                waiting.add(new int[]{r, c});
                int total = 0;
                while (!waiting.isEmpty()) {
                    int[] cell = waiting.remove();
                    int y = cell[0], x = cell[1];
                    total += grid[y][x];
                    for (int[] d : dirs) {
                        int ny = y + d[0], nx = x + d[1];
                        if (ny >= 0 && ny < m && nx >= 0 && nx < n && grid[ny][nx] > 0 && !visited[ny][nx]) {
                            visited[ny][nx] = true;
                            waiting.add(new int[]{ny, nx});
                        }
                    }
                }
                best = Math.max(best, total);
            }
        }
        return best;
    }
}
