class Solution {
    public int maxMoves(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        // A cell's count is the most steps you can make from it. best holds one column of counts.
        int[] best = new int[rows];
        for (int c = cols - 2; c >= 0; c--) {
            int[] after = best;  // the counts of the column to the right
            best = new int[rows];
            for (int r = 0; r < rows; r++) {
                int here = grid[r][c];
                int up = r - 1, down = r + 1, right = c + 1;
                for (int nr = up; nr <= down; nr++) {
                    if (nr >= 0 && nr < rows && grid[nr][right] > here) {
                        best[r] = Math.max(best[r], after[nr] + 1);
                    }
                }
            }
        }
        int answer = 0;
        for (int b : best) answer = Math.max(answer, b);
        return answer;
    }
}
