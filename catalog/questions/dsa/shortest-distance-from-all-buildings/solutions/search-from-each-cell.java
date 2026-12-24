class Solution {
    public int shortestDistance(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        int[] dr = {1, -1, 0, 0}, dc = {0, 0, 1, -1};
        int buildings = 0;
        for (int[] row : grid) for (int value : row) if (value == 1) buildings++;
        int best = -1;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] != 0) continue;
                boolean[][] seen = new boolean[m][n];
                seen[r][c] = true;
                Map<Integer, Integer> found = new HashMap<>(); // each building met, with its distance from (r, c)
                int total = 0;
                List<int[]> queue = new ArrayList<>();
                queue.add(new int[]{r, c, 0});
                int head = 0;
                while (head < queue.size()) {
                    int[] cell = queue.get(head++);
                    int x = cell[0], y = cell[1], steps = cell[2];
                    for (int k = 0; k < 4; k++) {
                        int nx = x + dr[k], ny = y + dc[k];
                        if (nx < 0 || ny < 0 || nx >= m || ny >= n) continue;
                        if (grid[nx][ny] == 1 && !found.containsKey(nx * n + ny)) {
                            found.put(nx * n + ny, steps + 1); // a building is met, never walked through
                            total += steps + 1;
                        } else if (grid[nx][ny] == 0 && !seen[nx][ny]) {
                            seen[nx][ny] = true;
                            queue.add(new int[]{nx, ny, steps + 1});
                        }
                    }
                }
                if (found.size() == buildings && (best == -1 || total < best)) best = total;
            }
        }
        return best;
    }
}
