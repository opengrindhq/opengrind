class Solution {
    public int minPathCost(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        int[][] best = new int[rows][cols];
        for (int[] row : best) Arrays.fill(row, Integer.MAX_VALUE);
        PriorityQueue<int[]> pq = new PriorityQueue<>((x, y) -> Integer.compare(x[0], y[0]));
        best[0][0] = grid[0][0];
        pq.add(new int[]{grid[0][0], 0, 0});
        int[][] dirs = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        while (!pq.isEmpty()) {
            int[] cur = pq.poll();
            int cost = cur[0], r = cur[1], c = cur[2];
            if (r == rows - 1 && c == cols - 1) return cost;
            if (cost > best[r][c]) continue;
            for (int[] d : dirs) {
                int nr = r + d[0], nc = c + d[1];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols) {
                    int total = cost + grid[nr][nc];
                    if (total < best[nr][nc]) {
                        best[nr][nc] = total;
                        pq.add(new int[]{total, nr, nc});
                    }
                }
            }
        }
        return best[rows - 1][cols - 1];
    }
}
