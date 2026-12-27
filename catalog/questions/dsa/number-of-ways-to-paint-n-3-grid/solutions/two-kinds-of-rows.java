class Solution {
    public int numOfWays(int n) {
        final long MOD = 1_000_000_007L;
        // Paintings so far, counted by their last row: two colors (like R Y R) or three colors (like R Y G).
        long two = 6, three = 6;
        for (int row = 2; row <= n; row++) {
            // Both new counts are worked out from the old ones before either is replaced.
            long nextTwo = (3 * two + 2 * three) % MOD;
            long nextThree = (2 * two + 2 * three) % MOD;
            two = nextTwo;
            three = nextThree;
        }
        long total = (two + three) % MOD;
        return (int) total;
    }
}
