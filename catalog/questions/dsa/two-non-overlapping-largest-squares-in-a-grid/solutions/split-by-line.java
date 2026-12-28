class Solution {
    private static int largest(int[] row) {
        int most = 0;
        for (int value : row) most = Math.max(most, value);
        return most;
    }

    private static int splitBest(int[][] ending, int[][] starting) {
        int lines = ending.length;
        // before[cut]: the largest square inside the first `cut` lines.
        int[] before = new int[lines + 1];
        for (int line = 1; line <= lines; line++)
            before[line] = Math.max(before[line - 1], largest(ending[line - 1]));
        // after[cut]: the largest square inside the other lines.
        int[] after = new int[lines + 1];
        for (int line = lines - 1; line >= 0; line--)
            after[line] = Math.max(after[line + 1], largest(starting[line]));
        int best = 0;
        for (int cut = 1; cut < lines; cut++) {
            int sideBefore = before[cut];
            int sideAfter = after[cut];
            int pair = Math.min(sideBefore, sideAfter);
            best = Math.max(best, pair);
        }
        return best;
    }

    private static int[][] transpose(int[][] table) {
        int[][] turned = new int[table[0].length][table.length];
        for (int r = 0; r < table.length; r++)
            for (int c = 0; c < table[0].length; c++) turned[c][r] = table[r][c];
        return turned;
    }

    public int largestSquarePair(boolean[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        // ends[r][c]: side of the largest usable square whose bottom-right cell is (r, c).
        int[][] ends = new int[rows][cols];
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
                if (grid[r][c]) {
                    int smallest = 0;
                    if (r > 0 && c > 0) {
                        int up = ends[r - 1][c];
                        int left = ends[r][c - 1];
                        int upLeft = ends[r - 1][c - 1];
                        smallest = Math.min(up, Math.min(left, upLeft));
                    }
                    ends[r][c] = smallest + 1;
                }
        // starts[i][j]: the same, for the square whose top-left cell is (i, j).
        int[][] starts = new int[rows][cols];
        for (int i = rows - 1; i >= 0; i--)
            for (int j = cols - 1; j >= 0; j--)
                if (grid[i][j]) {
                    starts[i][j] = 1;
                    if (i + 1 < rows && j + 1 < cols)
                        starts[i][j] += Math.min(starts[i + 1][j], Math.min(starts[i][j + 1], starts[i + 1][j + 1]));
                }
        int byRows = splitBest(ends, starts);
        int byCols = splitBest(transpose(ends), transpose(starts));
        return Math.max(byRows, byCols);
    }
}
