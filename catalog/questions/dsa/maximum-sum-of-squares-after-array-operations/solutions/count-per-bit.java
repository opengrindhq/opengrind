class Solution {
    public int maxSum(int[] nums, int k) {
        long MOD = 1000000007L;
        int n = nums.length;
        int[] counts = new int[30];
        for (int x : nums)
            for (int b = 0; b < 30; b++)
                if (((x >> b) & 1) == 1) counts[b]++;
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
            long v = value % MOD;
            total = (total + v * v) % MOD;
            value -= leaving[i];
        }
        return (int) total;
    }
}
