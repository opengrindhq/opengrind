class Solution {
    public int countSubarraysWithLcm(int[] nums, int k) {
        int count = 0;
        for (int start = 0; start < nums.length; start++) {
            for (int end = start; end < nums.length; end++) {
                long value = 1;  // start again from nothing for every subarray
                for (int i = start; i <= end; i++) {
                    long x = nums[i];
                    value = value / gcd(value, x) * x;
                    // An LCM never shrinks, so past k it can't be k. Leave before it overflows.
                    if (value > k) break;
                }
                if (value == k) count++;
            }
        }
        return count;
    }

    private static long gcd(long a, long b) {
        while (b != 0) {
            long t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}
