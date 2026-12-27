class Solution {
    public int[][] colorBorder(int[][] grid, int row, int col, int color) {
        int m = grid.length, n = grid[0].length;
        int start = grid[row][col];
        int[][] dirs = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        boolean[][] seen = new boolean[m][n];
        List<int[]> border = new ArrayList<>();
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        queue.add(new int[]{row, col});
        seen[row][col] = true;
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            int r = cur[0], c = cur[1];
            int[] sides = new int[4]; // the color above, below, left and right; 0 is off the grid
            int same = 0;
            for (int k = 0; k < 4; k++) {
                int nr = r + dirs[k][0], nc = c + dirs[k][1];
                int side = nr >= 0 && nr < m && nc >= 0 && nc < n ? grid[nr][nc] : 0;
                sides[k] = side;
                if (side == start) same++;
                if (side == start && !seen[nr][nc]) {
                    seen[nr][nc] = true;
                    queue.add(new int[]{nr, nc});
                }
            }
            if (same < 4) border.add(cur);
        }
        // Paint only after the walk, so every check above saw the original colors.
        for (int[] cell : border) grid[cell[0]][cell[1]] = color;
        return grid;
    }
}
