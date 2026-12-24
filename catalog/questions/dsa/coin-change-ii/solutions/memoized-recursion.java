class Solution {
    private int n;
    private int[][] memo;

    public int change(int amount, int[] coins) {
        n = coins.length;
        // memo[i][rest]: ways to pay rest with the coins from position i on.
        // -1 means not worked out yet.
        memo = new int[n][amount + 1];
        for (int[] row : memo) {
            java.util.Arrays.fill(row, -1);
        }
        return count(coins, 0, amount);
    }

    private int count(int[] coins, int i, int rest) {
        if (rest == 0) {
            return 1;
        }
        if (i == n) {
            return 0;
        }
        if (memo[i][rest] != -1) {
            return memo[i][rest];
        }
        int coin = coins[i];
        int skip = count(coins, i + 1, rest);
        int use = 0;
        int left = rest - coin;
        if (left >= 0) {
            use = count(coins, i, left);
        }
        int ways = skip + use;
        memo[i][rest] = ways;
        return ways;
    }
}
