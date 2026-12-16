class Solution {
    private int unreachable;
    private int[] memo;

    public int coinChange(int[] coins, int amount) {
        // amount + 1 coins is more than any real answer needs, so it marks "can't be paid".
        unreachable = amount + 1;
        // -1 marks a remainder not worked out yet.
        memo = new int[amount + 1];
        java.util.Arrays.fill(memo, -1);
        memo[0] = 0;
        int result = fewest(coins, amount);
        return result == unreachable ? -1 : result;
    }

    private int fewest(int[] coins, int rest) {
        if (memo[rest] != -1) {
            return memo[rest];
        }
        int best = unreachable;
        for (int coin : coins) {
            if (coin <= rest) {
                int left = rest - coin;
                int after = fewest(coins, left);  // coins still needed after this one
                int count = after + 1;
                best = Math.min(best, count);
            }
        }
        // Cache unreachable remainders too, or they are explored again and again.
        memo[rest] = best;
        return best;
    }
}
