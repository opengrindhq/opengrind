class Solution {
    private static final int[] DR = {1, 0, 0, -1};
    private static final int[] DC = {0, -1, 1, 0};
    private static final char[] LETTERS = {'D', 'L', 'R', 'U'};
    private int[][] grid;
    private int n, m, startRow, startCol;
    private StringBuilder out;  // the letters of the walk being tried

    public String smallestClosedWalk(int[][] grid, int startRow, int startCol, int k) {
        this.grid = grid;
        this.n = grid.length;
        this.m = grid[0].length;
        this.startRow = startRow;
        this.startCol = startCol;
        this.out = new StringBuilder();
        walk(startRow, startCol, k);
        return out.toString();
    }

    private boolean walk(int r, int c, int left) {
        if (left == 0) {
            boolean home = r == startRow && c == startCol;
            return home;
        }
        for (int d = 0; d < 4; d++) {
            int nr = r + DR[d], nc = c + DC[d];
            if (nr >= 0 && nr < n && nc >= 0 && nc < m && grid[nr][nc] == 0) {
                out.append(LETTERS[d]);
                if (walk(nr, nc, left - 1)) return true;
                out.setLength(out.length() - 1);
            }
        }
        return false;  // every letter from here failed
    }
}
