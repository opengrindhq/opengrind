class Solution {
    public int detonationTime(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        int[][] state = new int[rows][];
        for (int r = 0; r < rows; r++) state[r] = grid[r].clone();
        int[] dr = {-1, 1, 0, 0};
        int[] dc = {0, 0, -1, 1};
        int minute = 0;
        while (true) {
            // Collect first, so a bomb set off in this minute waits for the next one.
            List<int[]> exploding = new ArrayList<>();
            for (int r = 0; r < rows; r++) {
                for (int c = 0; c < cols; c++) {
                    if (state[r][c] == 2) exploding.add(new int[]{r, c});
                }
            }
            if (exploding.isEmpty()) break;
            minute++;
            for (int[] bomb : exploding) {
                int r = bomb[0], c = bomb[1];
                state[r][c] = 3;
                for (int k = 0; k < 4; k++) {
                    int nr = r + dr[k], nc = c + dc[k];
                    if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && state[nr][nc] == 1) {
                        state[nr][nc] = 2;
                    }
                }
            }
        }
        for (int[] row : state) {
            for (int cell : row) {
                if (cell == 1) return -1;
            }
        }
        return minute;
    }
}
