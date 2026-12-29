class Solution {
    public int maxSum(int[] nums, int k) {
        final long MOD = 1000000007L;
        int n = nums.length;
        // counts[b] is how many numbers have bit b set.
        int[] counts = new int[30];
        for (int x : nums)
            for (int b = 0; b < 30; b++)
                if (((x >> b) & 1) == 1) counts[b]++;
        // leaving[c] adds up the bits that exactly c numbers have: value c is the last one to hold them.
        long[] leaving = new long[n + 2];
        long value = 0;
        for (int b = 0; b < 30; b++) {
            if (counts[b] > 0) {
                value += 1L << b;
                leaving[counts[b]] += 1L << b;
            }
        }
        long total = 0;
        for (int i = 1; i <= k; i++) {
            long best = value;  // the i-th largest value: every bit that at least i numbers have
            long square = best * best;  // below 2^60, so it fits in 64 bits
            total = (total + square) % MOD;
            value -= leaving[i];
        }
        return (int) total;
    }
}
