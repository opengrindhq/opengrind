class Solution {
    public int orangesRotting(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        int[][] tray = new int[rows][];
        for (int r = 0; r < rows; r++) tray[r] = grid[r].clone();
        int[] dr = {-1, 1, 0, 0};
        int[] dc = {0, 0, -1, 1};
        int minutes = 0;
        while (true) {
            // Collect first, so the oranges that rot this minute can't pass the rot on within it.
            List<int[]> rotting = new ArrayList<>();
            for (int r = 0; r < rows; r++) {
                for (int c = 0; c < cols; c++) {
                    if (tray[r][c] != 1) continue;
                    for (int d = 0; d < 4; d++) {
                        int nr = r + dr[d], nc = c + dc[d];
                        if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && tray[nr][nc] == 2) {
                            rotting.add(new int[]{r, c});
                            break;
                        }
                    }
                }
            }
            if (rotting.isEmpty()) break;
            for (int[] cell : rotting) tray[cell[0]][cell[1]] = 2;
            minutes++;
        }
        for (int[] row : tray) {
            for (int cell : row) {
                if (cell == 1) return -1;
            }
        }
        return minutes;
    }
}
