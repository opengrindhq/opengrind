class Solution {
    public int countGoodSubsequences(String binary) {
        final long MOD = 1_000_000_007L;
        long[] ends = new long[2];
        boolean hasZero = false;
        for (int i = 0; i < binary.length(); i++) {
            int bit = binary.charAt(i) == '1' ? 1 : 0;
            if (bit == 0) hasZero = true;
            long total = (ends[0] + ends[1]) % MOD;
            ends[bit] = (total + bit) % MOD;
        }
        return (int) ((ends[0] + ends[1] + (hasZero ? 1 : 0)) % MOD);
    }
}
