class Solution {
    private static final long MOD = 1000000007L;

    public int countGappedCombinations(int[] coins, int target, int gap) {
        return (int) build(coins, gap, target, 0, 0);
    }

    // Ways to pay `rest` after paying the coins `before` and then `last` (0 for none yet).
    private long build(int[] coins, int gap, int rest, int before, int last) {
        int differ = before - last;
        if (before > 0 && 0 < differ && differ < gap) {
            return 0;  // two denominations too close together
        }
        if (rest == 0) {
            return 1;
        }
        long ways = 0;
        for (int coin : coins) {
            // Largest coin first: never pay a coin bigger than the one before it.
            if (coin <= rest && (last == 0 || coin <= last)) {
                int left = rest - coin;
                ways += build(coins, gap, left, last, coin);
            }
        }
        return ways % MOD;
    }
}
