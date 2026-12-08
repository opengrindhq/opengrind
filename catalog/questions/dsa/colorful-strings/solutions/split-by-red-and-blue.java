class Solution {
    public long countStrings(int n, int r, int b, int g) {
        long[][] c = new long[n + 1][n + 1];
        for (int i = 0; i <= n; i++) {
            c[i][0] = 1;
            for (int j = 1; j <= i; j++) {
                c[i][j] = c[i - 1][j - 1] + c[i - 1][j];
            }
        }
        long total = 0;
        for (int red = r; red <= n - b - g; red++) {
            for (int blue = b; blue <= n - red - g; blue++) {
                total += c[n][red] * c[n - red][blue];
            }
        }
        return total;
    }
}
