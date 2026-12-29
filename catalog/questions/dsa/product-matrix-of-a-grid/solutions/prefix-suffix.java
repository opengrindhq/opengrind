class Solution {
    public int[][] constructProductMatrix(int[][] grid) {
        final long MOD = 12345;
        int n = grid.length, m = grid[0].length;
        int size = n * m;

        long[] flat = new long[size];
        int filled = 0;
        for (int[] row : grid)
            for (int v : row) flat[filled++] = v % MOD;

        // prefix[k] is the product of the k values before position k, modulo MOD.
        long[] prefix = new long[size + 1];
        prefix[0] = 1;
        for (int i = 0; i < size; i++) {
            int end = i + 1;
            long left = prefix[i] * flat[i];
            prefix[end] = left % MOD;
        }

        // suffix[k] is the product of the values from position k to the end, modulo MOD.
        long[] suffix = new long[size + 1];
        suffix[size] = 1;
        for (int j = size - 1; j >= 0; j--) {
            int start = j + 1;
            long right = suffix[start] * flat[j];
            suffix[j] = right % MOD;
        }

        int[][] answer = new int[n][m];
        for (int k = 0; k < size; k++) {
            int r = k / m, c = k % m;
            long before = prefix[k], after = suffix[k + 1];
            long product = before * after;
            answer[r][c] = (int) (product % MOD);
        }
        return answer;
    }
}
