class Solution {
    public int minPaintCost(int[][] costs) {
        int low = 0, second = 0, lowColor = -1;
        for (int[] row : costs) {
            int[] dp = new int[row.length];
            for (int c = 0; c < row.length; c++)
                dp[c] = row[c] + (c == lowColor ? second : low);
            lowColor = 0;
            for (int c = 1; c < dp.length; c++)
                if (dp[c] < dp[lowColor]) lowColor = c;
            low = dp[lowColor];
            second = Integer.MAX_VALUE;
            for (int c = 0; c < dp.length; c++)
                if (c != lowColor) second = Math.min(second, dp[c]);
        }
        return low;
    }
}
