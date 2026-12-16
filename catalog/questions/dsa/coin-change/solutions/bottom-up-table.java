class Solution {
    public int coinChange(int[] coins, int amount) {
        // amount + 1 coins is more than any real answer needs, so it marks "can't be paid".
        int unreachable = amount + 1;
        int[] best = new int[amount + 1];
        java.util.Arrays.fill(best, unreachable);
        best[0] = 0;
        for (int total = 1; total <= amount; total++) {
            int fewest = unreachable;
            for (int coin : coins) {
                // coin <= total first, so total - coin never overflows or goes negative.
                if (coin <= total) {
                    int left = total - coin;
                    fewest = Math.min(fewest, best[left] + 1);
                }
            }
            best[total] = fewest;
        }
        return best[amount] == unreachable ? -1 : best[amount];
    }
}
