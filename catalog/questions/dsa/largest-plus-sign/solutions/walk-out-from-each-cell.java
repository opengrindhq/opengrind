class Solution {
    public int orderOfLargestPlusSign(int n, int[][] mines) {
        int[][] grid = new int[n][n];
        for (int[] line : grid) {
            Arrays.fill(line, 1);
        }
        for (int[] mine : mines) {
            grid[mine[0]][mine[1]] = 0;
        }
        // order[r][c]: the order of the largest plus sign centred there.
        int[][] order = new int[n][n];
        int best = 0;
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                int k = 0;
                // Ring k: the four cells k steps away from the centre, which must all hold ones.
                while (r - k >= 0 && r + k < n && c - k >= 0 && c + k < n
                        && grid[r - k][c] == 1 && grid[r + k][c] == 1
                        && grid[r][c - k] == 1 && grid[r][c + k] == 1) {
                    k++;
                }
                order[r][c] = k;
                best = Math.max(best, k);
            }
        }
        return best;
    }
}
