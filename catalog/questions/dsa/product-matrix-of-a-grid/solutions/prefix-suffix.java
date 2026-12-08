class Solution {
    public int[][] constructProductMatrix(int[][] grid) {
        final long MOD = 12345;
        int n = grid.length, m = grid[0].length;
        int total = n * m;

        long[] flat = new long[total];
        for (int r = 0; r < n; r++)
            for (int c = 0; c < m; c++)
                flat[r * m + c] = grid[r][c] % MOD;

        long[] prefix = new long[total + 1], suffix = new long[total + 1];
        prefix[0] = 1;
        suffix[total] = 1;
        for (int k = 0; k < total; k++)
            prefix[k + 1] = prefix[k] * flat[k] % MOD;
        for (int k = total - 1; k >= 0; k--)
            suffix[k] = suffix[k + 1] * flat[k] % MOD;

        int[][] answer = new int[n][m];
        for (int r = 0; r < n; r++)
            for (int c = 0; c < m; c++) {
                int k = r * m + c;
                answer[r][c] = (int) (prefix[k] * suffix[k + 1] % MOD);
            }
        return answer;
    }
}
