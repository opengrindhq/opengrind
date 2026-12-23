class Solution {
    public int largestIsland(int[][] grid) {
        int n = grid.length;
        int[] dr = {-1, 1, 0, 0};
        int[] dc = {0, 0, -1, 1};
        int best = 0;
        for (int si = 0; si < n; si++) {
            for (int sj = 0; sj < n; sj++) {
                if (grid[si][sj] == 1) continue;
                grid[si][sj] = 1;  // flip this zero, measure the island it joins, then put the zero back
                boolean[][] seen = new boolean[n][n];
                seen[si][sj] = true;
                int size = 0;
                ArrayDeque<int[]> queue = new ArrayDeque<>();
                queue.add(new int[]{si, sj});
                while (!queue.isEmpty()) {
                    int[] cur = queue.poll();
                    size++;
                    for (int d = 0; d < 4; d++) {
                        int ni = cur[0] + dr[d], nj = cur[1] + dc[d];
                        if (ni >= 0 && ni < n && nj >= 0 && nj < n && grid[ni][nj] == 1 && !seen[ni][nj]) {
                            seen[ni][nj] = true;
                            queue.add(new int[]{ni, nj});
                        }
                    }
                }
                best = Math.max(best, size);
                grid[si][sj] = 0;
            }
        }
        return best > 0 ? best : n * n;  // with no zero at all, the grid is one island
    }
}
