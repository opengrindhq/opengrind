class Solution {
    public int minSmoke(int[] colors) {
        int n = colors.length;
        // prefix[i]: the plain sum of the first i colors.
        int[] prefix = new int[n + 1];
        for (int p = 0; p < n; p++) prefix[p + 1] = prefix[p] + colors[p];
        // best[i][j]: the least smoke to merge potions i through j into one. A potion alone makes none.
        int[][] best = new int[n][n];
        for (int length = 2; length <= n; length++) {
            for (int i = 0; i + length - 1 < n; i++) {
                int j = i + length - 1;
                int cheapest = Integer.MAX_VALUE;
                for (int k = i; k < j; k++) {
                    // The last merge comes after potion k. Each side is one potion by then.
                    int before = best[i][k];
                    int after = best[k + 1][j];
                    int left = (prefix[k + 1] - prefix[i]) % 100;
                    int right = (prefix[j + 1] - prefix[k + 1]) % 100;
                    int merge = left * right;
                    int total = before + after + merge;
                    cheapest = Math.min(cheapest, total);
                }
                best[i][j] = cheapest;
            }
        }
        return best[0][n - 1];
    }
}
