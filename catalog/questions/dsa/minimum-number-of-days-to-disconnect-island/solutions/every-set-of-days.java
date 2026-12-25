class Solution {
    public int minDays(int[][] grid) {
        List<int[]> land = new ArrayList<>();
        for (int r = 0; r < grid.length; r++) {
            for (int c = 0; c < grid[0].length; c++) {
                if (grid[r][c] == 1) {
                    land.add(new int[] {r, c});
                }
            }
        }
        for (int days = 0; days <= land.size(); days++) {
            if (tryDays(grid, land, days, 0, new ArrayList<>())) {
                return days;
            }
        }
        return land.size();
    }

    // Try every set of `days` land cells that starts with the ones already picked.
    private static boolean tryDays(int[][] grid, List<int[]> land, int days, int start, List<int[]> picked) {
        if (picked.size() == days) {
            int[][] flipped = new int[grid.length][];
            for (int i = 0; i < grid.length; i++) {
                flipped[i] = grid[i].clone();
            }
            for (int[] cell : picked) {
                flipped[cell[0]][cell[1]] = 0;
            }
            List<List<int[]>> islands = findIslands(flipped);
            return islands.size() != 1;
        }
        for (int i = start; i < land.size(); i++) {
            picked.add(land.get(i));
            if (tryDays(grid, land, days, i + 1, picked)) {
                return true;
            }
            picked.remove(picked.size() - 1);
        }
        return false;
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
