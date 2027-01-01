class Solution {
    public int countBinaryStrings(int n) {
        final long MOD = 1_000_000_007L;
        // Counts for length 1: the strings 0 and 1.
        long endingZero = 1, endingOne = 1;
        for (int length = 2; length <= n; length++) {
            long newZero = (endingZero + endingOne) % MOD;
            long newOne = endingZero;
            endingZero = newZero;
            endingOne = newOne;
        }
        long total = (endingZero + endingOne) % MOD;
        return (int) total;
    }
}
