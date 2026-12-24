class Solution {
    public int change(int amount, int[] coins) {
        return count(coins, 0, amount);
    }

    // Ways to pay `rest` with the coins from position i on.
    private int count(int[] coins, int i, int rest) {
        if (rest == 0) {
            return 1;
        }
        if (i == coins.length) {
            return 0;
        }
        int coin = coins[i];
        int skip = count(coins, i + 1, rest);
        int use = 0;
        int left = rest - coin;
        if (left >= 0) {
            use = count(coins, i, left);  // stay on i: this coin may be used again
        }
        int ways = skip + use;
        return ways;
    }
}
