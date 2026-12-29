class Solution {
    public int countSubarraysWithLcm(int[] nums, int k) {
        int count = 0;
        for (int start = 0; start < nums.length; start++) {
            long value = 1;
            for (int end = start; end < nums.length; end++) {
                value = value / gcd(value, nums[end]) * nums[end];  // the LCM of nums[start..end]
                long remainder = k % value;
                // Every longer subarray from this start has an LCM that is a multiple of value.
                if (remainder != 0) break;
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
