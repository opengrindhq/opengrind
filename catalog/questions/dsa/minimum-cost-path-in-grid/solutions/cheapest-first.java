class Solution {
    public int minPathCost(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        // The least total known for each cell.
        int[][] best = new int[rows][cols];
        for (int[] row : best) Arrays.fill(row, Integer.MAX_VALUE);
        // Entries are {total, row, column}, smallest total first.
        PriorityQueue<int[]> heap = new PriorityQueue<>((x, y) -> Integer.compare(x[0], y[0]));
        best[0][0] = grid[0][0];
        heap.add(new int[]{grid[0][0], 0, 0});
        int[][] dirs = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        while (!heap.isEmpty()) {
            int[] cur = heap.poll();
            int cost = cur[0], r = cur[1], c = cur[2];
            List<int[]> found = new ArrayList<>(); // the cells given a total from here: row, column, own cost, total
            if (r == rows - 1 && c == cols - 1) return cost;
            if (cost > best[r][c]) continue;
            for (int[] d : dirs) {
                int nr = r + d[0], nc = c + d[1];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols) {
                    int total = cost + grid[nr][nc];
                    if (total < best[nr][nc]) {
                        best[nr][nc] = total;
                        found.add(new int[]{nr, nc, grid[nr][nc], total});
                        heap.add(new int[]{total, nr, nc});
                    }
                }
            }
        }
        return best[rows - 1][cols - 1];
    }
}
