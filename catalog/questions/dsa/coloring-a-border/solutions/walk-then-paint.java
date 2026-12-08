class Solution {
    public int[][] colorBorder(int[][] grid, int row, int col, int color) {
        int m = grid.length, n = grid[0].length;
        int start = grid[row][col];
        int[][] dirs = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        boolean[][] seen = new boolean[m][n];
        List<int[]> border = new ArrayList<>();
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        queue.add(new int[]{row, col});
        seen[row][col] = true;
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            boolean onBorder = false;
            for (int[] d : dirs) {
                int nr = cur[0] + d[0], nc = cur[1] + d[1];
                if (nr < 0 || nr >= m || nc < 0 || nc >= n || grid[nr][nc] != start) {
                    onBorder = true;
                } else if (!seen[nr][nc]) {
                    seen[nr][nc] = true;
                    queue.add(new int[]{nr, nc});
                }
            }
            if (onBorder) border.add(cur);
        }
        for (int[] cell : border) grid[cell[0]][cell[1]] = color;
        return grid;
    }
}
