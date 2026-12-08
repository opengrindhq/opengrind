class Solution {
    public int fewestMoves(int[][] grid, int battery, int vouchers) {
        int rows = grid.length, cols = grid[0].length;
        int slots = battery + 1, spares = vouchers + 1;
        boolean[] seen = new boolean[rows * cols * slots * spares];
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        seen[(battery) * spares + vouchers] = true;
        queue.add(new int[] {0, 0, battery, vouchers, 0});
        int[] dr = {1, -1, 0, 0}, dc = {0, 0, 1, -1};
        while (!queue.isEmpty()) {
            int[] s = queue.poll();
            int r = s[0], c = s[1], charge = s[2], spare = s[3], steps = s[4];
            if (r == rows - 1 && c == cols - 1) return steps;
            if (charge == 0) continue;
            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] == 1) continue;
                List<int[]> options = new ArrayList<>();
                options.add(new int[] {charge - 1, spare});
                if (grid[nr][nc] == 2 && spare > 0) options.add(new int[] {battery, spare - 1});
                for (int[] option : options) {
                    int id = ((nr * cols + nc) * slots + option[0]) * spares + option[1];
                    if (!seen[id]) {
                        seen[id] = true;
                        queue.add(new int[] {nr, nc, option[0], option[1], steps + 1});
                    }
                }
            }
        }
        return -1;
    }
}
