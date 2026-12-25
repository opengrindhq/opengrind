class Solution {
    public int profitableSchemes(int n, int minProfit, int[] group, int[] profit) {
        final long MOD = 1_000_000_007L;
        // ways[j][k]: sets of the crimes so far that need at most j members and earn at least k.
        // Before any crime there is only the empty set, which earns 0.
        long[][] ways = new long[n + 1][minProfit + 1];
        for (int j = 0; j <= n; j++) ways[j][0] = 1;
        for (int i = 0; i < group.length; i++) {
            int g = group[i], p = profit[i];
            // Going down in j: row j - g has not been changed for this crime yet, so no set takes it twice.
            for (int j = n; j >= g; j--) {
                int left = j - g;
                long[] leave = ways[j].clone();
                long[] take = new long[minProfit + 1];
                // Once this crime is taken, the rest must earn k - p. Below 0 there is nothing more to earn.
                for (int k = 0; k <= minProfit; k++) take[k] = ways[left][Math.max(0, k - p)];
                for (int k = 0; k <= minProfit; k++) ways[j][k] = (leave[k] + take[k]) % MOD;
            }
        }
        return (int) ways[n][minProfit];
    }
}
