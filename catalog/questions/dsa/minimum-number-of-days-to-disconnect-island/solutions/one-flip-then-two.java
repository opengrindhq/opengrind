class Solution {
    public int minDays(int[][] grid) {
        List<List<int[]>> islands = findIslands(grid);
        if (islands.size() != 1) {
            return 0;
        }
        int rows = grid.length, cols = grid[0].length;
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 1) {
                    int[][] flipped = new int[grid.length][];
                    for (int i = 0; i < grid.length; i++) {
                        flipped[i] = grid[i].clone();
                    }
                    flipped[r][c] = 0;
                    islands = findIslands(flipped);
                    if (islands.size() != 1) { // two or more, or none at all
                        return 1;
                    }
                }
            }
        }
        // The first land cell has at most two land neighbours, so two days always do it.
        return 2;
    }

    private static List<List<int[]>> findIslands(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        boolean[][] seen = new boolean[rows][cols];
        int[][] steps = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};
        List<List<int[]>> islands = new ArrayList<>(); // the cells of each island
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (grid[r][c] == 1 && !seen[r][c]) {
                    seen[r][c] = true;
                    List<int[]> cells = new ArrayList<>();
                    cells.add(new int[] {r, c});
                    for (int i = 0; i < cells.size(); i++) { // the list grows as the walk finds new cells
                        int y = cells.get(i)[0], x = cells.get(i)[1];
                        for (int[] step : steps) {
                            int ny = y + step[0], nx = x + step[1];
                            if (ny >= 0 && ny < rows && nx >= 0 && nx < cols && grid[ny][nx] == 1 && !seen[ny][nx]) {
                                seen[ny][nx] = true;
                                cells.add(new int[] {ny, nx});
                            }
                        }
                    }
                    islands.add(cells);
                }
            }
        }
        return islands;
    }
}
