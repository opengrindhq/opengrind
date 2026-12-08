class Solution {
    public int minMoves(int[] arr) {
        int n = arr.length;
        final int INF = 1000000000;
        int[][] f = new int[n][n];
        int[][] s = new int[n][n];
        int[][] u = new int[n][n];
        int[][] p = new int[n][n];
        for (int i = 0; i < n; i++) {
            Arrays.fill(u[i], INF);
            Arrays.fill(p[i], INF);
        }
        for (int len = 1; len <= n; len++) {
            for (int i = 0; i + len - 1 < n; i++) {
                int j = i + len - 1;
                if (i < j) {
                    int best = clear(f, i + 1, j - 1);
                    for (int k = i + 1; k < j; k++) {
                        best = Math.min(best, clear(f, i + 1, k - 1) + u[k][j]);
                    }
                    s[i][j] = best;
                }
                int best = INF;
                for (int l = i; l < j; l++) {
                    if (arr[l] == arr[i]) best = Math.min(best, s[i][l] + clear(f, l + 1, j - 1));
                }
                u[i][j] = best;
                if (i == j) p[i][j] = 1;
                else if (arr[i] == arr[j]) p[i][j] = 1 + s[i][j];
                best = INF;
                for (int k = i; k <= j; k++) best = Math.min(best, p[i][k] + clear(f, k + 1, j));
                f[i][j] = best;
            }
        }
        return f[0][n - 1];
    }

    private static int clear(int[][] f, int a, int b) {
        return a > b ? 0 : f[a][b];
    }
}
