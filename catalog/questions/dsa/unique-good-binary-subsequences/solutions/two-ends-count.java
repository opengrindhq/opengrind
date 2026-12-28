class Solution {
    public int countGoodSubsequences(String binary) {
        final long MOD = 1_000_000_007L;
        // ends[b]: different good strings that start with 1 and end in bit b.
        long[] ends = new long[2];
        int loneZero = 0; // becomes 1 once a 0 is read: the single string 0 is good too
        for (int i = 0; i < binary.length(); i++) {
            int bit = binary.charAt(i) == '1' ? 1 : 0;
            if (bit == 0) loneZero = 1;
            long total = (ends[0] + ends[1]) % MOD;
            // Every string so far gains this bit, and a 1 is also a string by itself.
            // The old strings ending in this bit are among them, so the old count is replaced.
            ends[bit] = (total + bit) % MOD;
        }
        return (int) ((ends[0] + ends[1] + loneZero) % MOD);
    }
}
