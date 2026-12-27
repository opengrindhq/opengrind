class Solution {
    public int latestDayToCross(int row, int col, int[][] cells) {
        int day = 0;
        while (day < cells.length) {
            int nextDay = day + 1;
            if (!canCross(row, col, cells, nextDay)) break;  // a flooded cell never dries, so no later day crosses either
            day = nextDay;
        }
        return day;
    }

    private boolean canCross(int row, int col, int[][] cells, int day) {
        boolean[][] flooded = new boolean[row][col];
        for (int i = 0; i < day; i++) flooded[cells[i][0] - 1][cells[i][1] - 1] = true;
        boolean[][] reached = new boolean[row][col];
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        for (int c = 0; c < col; c++) {
            if (!flooded[0][c]) {
                reached[0][c] = true;
                queue.add(new int[]{0, c});
            }
        }
        int[][] steps = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        while (!queue.isEmpty()) {
            int[] cur = queue.poll();
            if (cur[0] == row - 1) return true;
            for (int[] s : steps) {
                int nr = cur[0] + s[0], nc = cur[1] + s[1];
                if (nr >= 0 && nr < row && nc >= 0 && nc < col && !reached[nr][nc] && !flooded[nr][nc]) {
                    reached[nr][nc] = true;
                    queue.add(new int[]{nr, nc});
                }
            }
        }
        return false;
    }
}
