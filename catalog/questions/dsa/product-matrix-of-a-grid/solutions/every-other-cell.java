class Solution {
    public int[][] constructProductMatrix(int[][] grid) {
        final long MOD = 12345;
        int n = grid.length, m = grid[0].length;
        int size = n * m;

        long[] flat = new long[size];
        int filled = 0;
        for (int[] row : grid)
            for (int v : row) flat[filled++] = v % MOD;

        int[][] answer = new int[n][m];
        for (int k = 0; k < size; k++) {
            int r = k / m, c = k % m;
            long product = 1;
            for (int j = 0; j < size; j++)
                if (j != k) product = product * flat[j] % MOD;
            answer[r][c] = (int) product;
        }
        return answer;
    }
}
