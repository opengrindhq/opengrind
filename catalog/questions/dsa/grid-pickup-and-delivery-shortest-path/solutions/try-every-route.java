class Solution {
    private char[][] grid;
    private int n, m;
    private final List<int[]> trail = new ArrayList<>(); // the cells on the route being walked, in order
    private boolean[][] used;

    public int minJourney(char[][] grid) {
        this.grid = grid;
        n = grid.length;
        m = grid[0].length;
        used = new boolean[n][m];
        int sr = 0, sc = 0, pr = 0, pc = 0, er = 0, ec = 0;
        for (int r = 0; r < n; r++)
            for (int c = 0; c < m; c++) {
                if (grid[r][c] == 'S') { sr = r; sc = c; }
                else if (grid[r][c] == 'P') { pr = r; pc = c; }
                else if (grid[r][c] == 'D') { er = r; ec = c; }
            }
        int first = walk(sr, sc, pr, pc, new int[][]{{1, 0}, {-1, 0}, {0, 1}, {0, -1}}, -1);
        if (first < 0) return -1;
        int second = walk(pr, pc, er, ec, new int[][]{{1, 0}, {0, 1}}, -1);
        if (second < 0) return -1;
        return first + second;
    }

    // Returns the fewest steps from the trail's first cell to the goal, or best if no route beats it.
    private int walk(int r, int c, int goalRow, int goalCol, int[][] moves, int best) {
        trail.add(new int[]{r, c});
        used[r][c] = true;
        if (r == goalRow && c == goalCol) {
            int length = trail.size() - 1;
            if (best < 0 || length < best) best = length;
        } else {
            for (int[] d : moves) {
                int nr = r + d[0], nc = c + d[1];
                if (nr >= 0 && nr < n && nc >= 0 && nc < m && !used[nr][nc] && grid[nr][nc] != '#')
                    best = walk(nr, nc, goalRow, goalCol, moves, best);
            }
        }
        trail.remove(trail.size() - 1);
        used[r][c] = false;
        return best;
    }
}
