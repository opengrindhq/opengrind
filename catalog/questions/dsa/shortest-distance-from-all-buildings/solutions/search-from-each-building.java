class Solution {
    public int shortestDistance(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        int[][] total = new int[m][n]; // the distances added up so far
        int[][] reach = new int[m][n]; // how many buildings have reached the cell
        int[] dr = {1, -1, 0, 0}, dc = {0, 0, 1, -1};
        List<int[]> buildings = new ArrayList<>();
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 1) buildings.add(new int[]{r, c});
            }
        }

        for (int[] building : buildings) {
            int br = building[0], bc = building[1];
            int[][] dist = new int[m][n];
            for (int[] row : dist) Arrays.fill(row, -1);
            dist[br][bc] = 0;
            List<int[]> queue = new ArrayList<>();
            queue.add(new int[]{br, bc});
            int head = 0;
            while (head < queue.size()) {
                int[] cell = queue.get(head++);
                int x = cell[0], y = cell[1];
                int steps = dist[x][y] + 1;
                for (int k = 0; k < 4; k++) {
                    int nx = x + dr[k], ny = y + dc[k];
                    if (nx < 0 || ny < 0 || nx >= m || ny >= n) continue;
                    if (grid[nx][ny] != 0 || dist[nx][ny] != -1) continue;
                    dist[nx][ny] = steps;
                    total[nx][ny] += steps;
                    reach[nx][ny]++;
                    queue.add(new int[]{nx, ny});
                }
            }
        }

        int best = -1;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 0 && reach[r][c] == buildings.size()) {
                    if (best == -1 || total[r][c] < best) best = total[r][c];
                }
            }
        }
        return best;
    }
}
