class Solution {
    public int minTotalDistance(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        List<int[]> homes = new ArrayList<>();
        for (int r = 0; r < m; r++)
            for (int c = 0; c < n; c++)
                if (grid[r][c] == 1) homes.add(new int[]{r, c});
        int best = Integer.MAX_VALUE;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                int down = 0, across = 0;
                for (int[] home : homes) {
                    down += Math.abs(home[0] - r);
                    across += Math.abs(home[1] - c);
                }
                int total = down + across;
                if (total < best) best = total;
            }
        }
        return best;
    }
}
