class Solution {
    public int[][] highestRankedKItems(int[][] grid, int[] pricing, int[] start, int k) {
        int m = grid.length, n = grid[0].length;
        int low = pricing[0], high = pricing[1];
        int[][] dist = new int[m][n];
        for (int[] row : dist) {
            Arrays.fill(row, -1);
        }
        dist[start[0]][start[1]] = 0;
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        queue.add(new int[]{start[0], start[1]});
        List<int[]> found = new ArrayList<>();
        int[] dr = {-1, 1, 0, 0};
        int[] dc = {0, 0, -1, 1};
        while (!queue.isEmpty()) {
            int[] cell = queue.poll();
            int r = cell[0], c = cell[1];
            int steps = dist[r][c];
            int price = grid[r][c];
            if (price >= low && price <= high) {
                found.add(new int[]{steps, price, r, c});
            }
            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && grid[nr][nc] != 0 && dist[nr][nc] < 0) {
                    dist[nr][nc] = steps + 1;
                    queue.add(new int[]{nr, nc});
                }
            }
        }
        found.sort((a, b) -> {
            for (int i = 0; i < 4; i++) {
                if (a[i] != b[i]) return Integer.compare(a[i], b[i]);
            }
            return 0;
        });
        int count = Math.min(k, found.size());
        int[][] result = new int[count][];
        for (int i = 0; i < count; i++) {
            int row = found.get(i)[2], col = found.get(i)[3];
            result[i] = new int[]{row, col};
        }
        return result;
    }
}
