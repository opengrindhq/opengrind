class Solution {
    private static final long MOD = 1_000_000_007L;

    private long ways(int diceLeft, int remaining, int k) {
        if (diceLeft == 0) {
            return remaining == 0 ? 1 : 0;
        }
        long total = 0;
        for (int face = 1; face <= k; face++) {
            if (face > remaining) {
                break;
            }
            total += ways(diceLeft - 1, remaining - face, k);
        }
        return total % MOD;
    }

    public int numRollsToTarget(int n, int k, int target) {
        return (int) ways(n, target, k);
    }
}
