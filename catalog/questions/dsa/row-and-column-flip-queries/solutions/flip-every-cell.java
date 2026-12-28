class Solution {
    public int[] flipQueries(int m, int n, int[][] queries) {
        // Row 0 and column 0 are unused, so an index from a query is an index here.
        int[][] grid = new int[m + 1][n + 1];
        List<Integer> out = new ArrayList<>();
        for (int[] q : queries) {
            int kind = q[0], axis = q[1], idx = q[2];
            if (kind == 1) {
                if (axis == 0) {
                    for (int c = 1; c <= n; c++) grid[idx][c] ^= 1;
                } else {
                    for (int r = 1; r <= m; r++) grid[r][idx] ^= 1;
                }
            } else {
                int zeros = 0;
                if (axis == 0) {
                    for (int c = 1; c <= n; c++) if (grid[idx][c] == 0) zeros++;
                } else {
                    for (int r = 1; r <= m; r++) if (grid[r][idx] == 0) zeros++;
                }
                out.add(zeros);
            }
        }
        int[] res = new int[out.size()];
        for (int i = 0; i < res.length; i++) {
            res[i] = out.get(i);
        }
        return res;
    }
}
