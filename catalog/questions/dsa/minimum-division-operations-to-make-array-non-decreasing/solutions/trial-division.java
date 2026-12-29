class Solution {
    public int minOperations(int[] nums) {
        int n = nums.length;
        int limit = 1;
        for (int x : nums) limit = Math.max(limit, x);
        // Each number's smallest prime factor: the first divisor from 2 up that works.
        int[] factors = new int[n];
        for (int j = 0; j < n; j++) {
            int value = nums[j];
            int d = 2;
            while (d * d <= value && value % d != 0) d++;
            // No divisor up to the square root means value is prime (or 1).
            int factor = d * d <= value ? d : value;
            factors[j] = factor;
        }
        int ops = 0;
        for (int i = n - 1; i >= 0; i--) {
            int x = nums[i];
            int small = factors[i];
            if (x <= limit) {
                limit = x;
            } else if (small <= limit) {
                ops++;
                limit = small;
            } else {
                return -1;
            }
        }
        return ops;
    }
}
