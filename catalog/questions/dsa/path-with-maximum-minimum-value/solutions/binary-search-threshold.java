class Solution {
    public int maximumMinimumPath(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        int[] sorted = new int[m * n];
        int count = 0;
        for (int[] row : grid)
            for (int v : row) sorted[count++] = v;
        Arrays.sort(sorted);
        int distinct = 0;
        int[] values = new int[sorted.length];
        for (int v : sorted) {
            if (distinct == 0 || values[distinct - 1] != v) values[distinct++] = v;
        }

        int lo = 0, hi = distinct - 1;
        while (lo < hi) {
            int mid = (lo + hi + 1) / 2;
            if (reachable(grid, values[mid])) lo = mid;
            else hi = mid - 1;
        }
        return values[lo];
    }

    private boolean reachable(int[][] grid, int threshold) {
        int m = grid.length, n = grid[0].length;
        if (grid[0][0] < threshold) return false;
        boolean[][] seen = new boolean[m][n];
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        seen[0][0] = true;
        queue.add(new int[] {0, 0});
        int[] dx = {1, -1, 0, 0};
        int[] dy = {0, 0, 1, -1};
        while (!queue.isEmpty()) {
            int[] cell = queue.poll();
            int i = cell[0], j = cell[1];
            if (i == m - 1 && j == n - 1) return true;
            for (int d = 0; d < 4; d++) {
                int x = i + dx[d], y = j + dy[d];
                if (x >= 0 && x < m && y >= 0 && y < n && !seen[x][y] && grid[x][y] >= threshold) {
                    seen[x][y] = true;
                    queue.add(new int[] {x, y});
                }
            }
        }
        return false;
    }
}
