class Solution {
    public int minHeightShelves(int[][] books, int shelfWidth) {
        int n = books.length;
        int[] dp = new int[n + 1];
        Arrays.fill(dp, 1_000_000_000);
        dp[0] = 0;

        for (int i = 1; i <= n; i++) {
            int width = 0;
            int maxH = 0;
            for (int j = i - 1; j >= 0; j--) {
                width += books[j][0];
                if (width > shelfWidth) break;
                maxH = Math.max(maxH, books[j][1]);
                dp[i] = Math.min(dp[i], dp[j] + maxH);
            }
        }

        return dp[n];
    }
}
