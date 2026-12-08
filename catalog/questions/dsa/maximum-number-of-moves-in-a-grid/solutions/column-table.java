class Solution {
    public int maxMoves(int[][] grid) {
        int rows = grid.length, cols = grid[0].length;
        int[] best = new int[rows];
        for (int c = cols - 2; c >= 0; c--) {
            int[] next = new int[rows];
            for (int r = 0; r < rows; r++) {
                for (int nr = r - 1; nr <= r + 1; nr++) {
                    if (nr >= 0 && nr < rows && grid[nr][c + 1] > grid[r][c]) {
                        next[r] = Math.max(next[r], best[nr] + 1);
                    }
                }
            }
            best = next;
        }
        int answer = 0;
        for (int b : best) answer = Math.max(answer, b);
        return answer;
    }
}
