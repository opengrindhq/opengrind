class Solution {
    public int minSmoke(int[] colors) {
        int n = colors.length;
        int[] prefix = new int[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + colors[i];
        int[][] best = new int[n][n];
        for (int len = 2; len <= n; len++) {
            for (int i = 0; i + len - 1 < n; i++) {
                int j = i + len - 1;
                int b = Integer.MAX_VALUE;
                for (int k = i; k < j; k++) {
                    int left = (prefix[k + 1] - prefix[i]) % 100;
                    int right = (prefix[j + 1] - prefix[k + 1]) % 100;
                    b = Math.min(b, best[i][k] + best[k + 1][j] + left * right);
                }
                best[i][j] = b;
            }
        }
        return best[0][n - 1];
    }
}
