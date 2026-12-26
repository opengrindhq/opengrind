class Solution {
    public int concatenatedBinary(int n) {
        final long MOD = 1_000_000_007L;
        long result = 0;
        for (int i = 1; i <= n; i++) {
            int width = 32 - Integer.numberOfLeadingZeros(i);
            long shifted = result << width;
            result = (shifted | i) % MOD;
        }
        return (int) result;
    }
}
