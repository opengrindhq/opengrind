class Solution {
    public int minimumEffortPath(int[][] heights) {
        int rows = heights.length, cols = heights[0].length;
        int highest = heights[0][0], lowest = heights[0][0];
        for (int[] row : heights) {
            for (int h : row) {
                highest = Math.max(highest, h);
                lowest = Math.min(lowest, h);
            }
        }
        int low = 0, high = highest - lowest;  // no step is bigger
        while (low < high) {
            int mid = low + (high - low) / 2;
            boolean[][] reached = flood(heights, mid);
            if (reached[rows - 1][cols - 1]) {
                high = mid;  // every bigger limit works too
            } else {
                low = mid + 1;  // every smaller limit fails too
            }
        }
        return low;
    }

    // Marks the cells found from the top-left over steps of at most limit. It stops at the corner.
    private static boolean[][] flood(int[][] heights, int limit) {
        int rows = heights.length, cols = heights[0].length;
        boolean[][] reached = new boolean[rows][cols];
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        reached[0][0] = true;
        queue.add(new int[] {0, 0});
        int[][] moves = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        while (!queue.isEmpty()) {
            int[] cell = queue.poll();
            int r = cell[0], c = cell[1];
            if (r == rows - 1 && c == cols - 1) {
                break;
            }
            for (int[] move : moves) {
                int nr = r + move[0], nc = c + move[1];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !reached[nr][nc]) {
                    int step = Math.abs(heights[nr][nc] - heights[r][c]);
                    if (step <= limit) {
                        reached[nr][nc] = true;
                        queue.add(new int[] {nr, nc});
                    }
                }
            }
        }
        return reached;
    }
}
