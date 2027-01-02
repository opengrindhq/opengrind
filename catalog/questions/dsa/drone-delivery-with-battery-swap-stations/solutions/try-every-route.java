class Solution {
    private int[][] grid;
    private int rows, cols, battery;

    public int fewestMoves(int[][] grid, int battery, int vouchers) {
        this.grid = grid;
        this.battery = battery;
        rows = grid.length;
        cols = grid[0].length;
        int fewest = fly(0, 0, battery, vouchers);
        return fewest;
    }

    // The fewest moves from here to the customer, or -1 if no route gets there.
    private int fly(int r, int c, int charge, int spare) {
        if (r == rows - 1 && c == cols - 1) return 0;
        int best = -1;
        if (charge == 0) return best;
        int[] dr = {-1, 0, 1, 0}, dc = {0, -1, 0, 1};
        for (int d = 0; d < 4; d++) {
            int nr = r + dr[d], nc = c + dc[d];
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] == 1) continue;
            List<int[]> options = new ArrayList<>();
            options.add(new int[] {charge - 1, spare});
            if (grid[nr][nc] == 2 && spare > 0) options.add(new int[] {battery, spare - 1});
            for (int[] option : options) {
                int rest = fly(nr, nc, option[0], option[1]);
                if (rest >= 0 && (best < 0 || rest + 1 < best)) best = rest + 1;
            }
        }
        return best;
    }
}
