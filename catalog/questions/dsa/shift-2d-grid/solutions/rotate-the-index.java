class Solution {
    public List<List<Integer>> shiftGrid(int[][] grid, int k) {
        int m = grid.length, n = grid[0].length;
        int total = m * n;
        int s = k % total;
        int[] shifted = new int[total];
        int p = 0;
        for (int[] row : grid) {
            for (int v : row) {
                shifted[(p + s) % total] = v;
                p++;
            }
        }
        List<List<Integer>> out = new ArrayList<>();
        for (int i = 0; i < m; i++) {
            List<Integer> row = new ArrayList<>();
            for (int j = 0; j < n; j++) row.add(shifted[i * n + j]);
            out.add(row);
        }
        return out;
    }
}
