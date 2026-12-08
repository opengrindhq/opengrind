class Solution {
    public int countSubarraysWithLcm(int[] nums, int k) {
        int count = 0;
        for (int start = 0; start < nums.length; start++) {
            long value = 1;
            for (int j = start; j < nums.length; j++) {
                value = value / gcd(value, nums[j]) * nums[j];
                // Longer subarrays from this start have a least common multiple that is a multiple of value.
                if (k % value != 0) break;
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
