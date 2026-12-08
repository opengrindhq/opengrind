class Solution {
    public int countBinaryStrings(int n) {
        final long MOD = 1_000_000_007L;
        long endZero = 1, endOne = 1;
        for (int i = 1; i < n; i++) {
            long nextZero = (endZero + endOne) % MOD;
            endOne = endZero;
            endZero = nextZero;
        }
        return (int) ((endZero + endOne) % MOD);
    }
}
