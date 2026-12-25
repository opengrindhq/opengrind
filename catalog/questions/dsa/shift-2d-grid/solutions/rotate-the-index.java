class Solution {
    public List<List<Integer>> shiftGrid(int[][] grid, int k) {
        int m = grid.length, n = grid[0].length;
        int total = m * n;
        int s = k % total;

        int[] flat = new int[total];
        int count = 0;
        for (int[] row : grid) {
            for (int value : row) flat[count++] = value;
        }

        int[] shifted = new int[total];
        for (int p = 0; p < total; p++) {
            int target = p + s;
            int place = target % total;
            shifted[place] = flat[p];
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
