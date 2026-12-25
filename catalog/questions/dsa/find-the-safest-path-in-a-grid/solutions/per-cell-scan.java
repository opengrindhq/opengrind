import java.util.*;

class Solution {
    public int maximumSafenessFactor(int[][] grid) {
        int n = grid.length;
        List<int[]> thieves = new ArrayList<>();
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 1) {
                    thieves.add(new int[]{r, c});
                }
            }
        }

        int[][] dist = new int[n][n];
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                int nearest = Integer.MAX_VALUE;
                for (int[] thief : thieves) {
                    int gap = Math.abs(r - thief[0]) + Math.abs(c - thief[1]);
                    nearest = Math.min(nearest, gap);
                }
                dist[r][c] = nearest;
            }
        }

        int[][] dirs = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        PriorityQueue<int[]> pq = new PriorityQueue<>((a, b) -> Integer.compare(b[0], a[0]));
        int[][] maxSafe = new int[n][n];
        for (int i = 0; i < n; i++) {
            Arrays.fill(maxSafe[i], -1);
        }
        pq.add(new int[]{dist[0][0], 0, 0});
        maxSafe[0][0] = dist[0][0];
        while (!pq.isEmpty()) {
            int[] cur = pq.poll();
            int d = cur[0], r = cur[1], c = cur[2];
            if (r == n - 1 && c == n - 1) {
                return d;
            }
            for (int[] dir : dirs) {
                int nr = r + dir[0];
                int nc = c + dir[1];
                if (nr >= 0 && nr < n && nc >= 0 && nc < n) {
                    int nxt = Math.min(d, dist[nr][nc]);
                    if (nxt > maxSafe[nr][nc]) {
                        maxSafe[nr][nc] = nxt;
                        pq.add(new int[]{nxt, nr, nc});
                    }
                }
            }
        }
        return 0;
    }
}
