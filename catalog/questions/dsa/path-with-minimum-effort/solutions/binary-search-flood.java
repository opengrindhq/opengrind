class Solution {
    public int minimumEffortPath(int[][] heights) {
        int highest = heights[0][0], lowest = heights[0][0];
        for (int[] row : heights) {
            for (int h : row) {
                highest = Math.max(highest, h);
                lowest = Math.min(lowest, h);
            }
        }
        int low = 0, high = highest - lowest;
        while (low < high) {
            int mid = low + (high - low) / 2;
            if (reachable(heights, mid)) {
                high = mid;
            } else {
                low = mid + 1;
            }
        }
        return low;
    }

    private static boolean reachable(int[][] heights, int limit) {
        int rows = heights.length, cols = heights[0].length;
        boolean[][] seen = new boolean[rows][cols];
        ArrayDeque<int[]> frontier = new ArrayDeque<>();
        seen[0][0] = true;
        frontier.add(new int[] {0, 0});
        int[][] steps = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        while (!frontier.isEmpty()) {
            int[] cell = frontier.poll();
            int r = cell[0], c = cell[1];
            if (r == rows - 1 && c == cols - 1) {
                return true;
            }
            for (int[] step : steps) {
                int nr = r + step[0], nc = c + step[1];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !seen[nr][nc]
                        && Math.abs(heights[nr][nc] - heights[r][c]) <= limit) {
                    seen[nr][nc] = true;
                    frontier.add(new int[] {nr, nc});
                }
            }
        }
        return false;
    }
}
