class Solution {
    public int profitableSchemes(int n, int minProfit, int[] group, int[] profit) {
        final long MOD = 1_000_000_007L;
        long[][] ways = new long[n + 1][minProfit + 1];
        for (int j = 0; j <= n; j++) ways[j][0] = 1;
        for (int i = 0; i < group.length; i++) {
            int g = group[i], p = profit[i];
            for (int j = n; j >= g; j--)
                for (int k = minProfit; k >= 0; k--)
                    ways[j][k] = (ways[j][k] + ways[j - g][Math.max(0, k - p)]) % MOD;
        }
        return (int) ways[n][minProfit];
    }
}
