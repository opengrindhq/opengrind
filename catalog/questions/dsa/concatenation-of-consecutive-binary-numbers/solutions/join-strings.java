class Solution {
    public int concatenatedBinary(int n) {
        final long MOD = 1_000_000_007L;
        StringBuilder joined = new StringBuilder();
        for (int i = 1; i <= n; i++) {
            String piece = Integer.toBinaryString(i);
            joined.append(piece);
        }
        // The whole value doesn't fit a long, so read the string digit by digit and keep only the remainder.
        long value = 0;
        for (int k = 0; k < joined.length(); k++) {
            value = (value * 2 + (joined.charAt(k) - '0')) % MOD;
        }
        return (int) value;
    }
}
