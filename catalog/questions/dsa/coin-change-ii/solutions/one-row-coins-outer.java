class Solution {
    public int change(int amount, int[] coins) {
        // ways[a]: combinations of the coins handled so far that pay exactly a.
        int[] ways = new int[amount + 1];
        ways[0] = 1;  // the empty combination
        for (int coin : coins) {
            // Upward, so ways[a - coin] already counts combinations that use this coin.
            for (int a = coin; a <= amount; a++) {
                ways[a] += ways[a - coin];
            }
        }
        return ways[amount];
    }
}
