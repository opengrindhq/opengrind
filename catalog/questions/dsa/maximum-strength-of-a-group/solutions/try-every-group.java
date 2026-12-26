class Solution {
    public long maxStrength(int[] nums) {
        int n = nums.length;
        long best = 0;
        for (int mask = 1; mask < (1 << n); mask++) {
            long product = 1;
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) {
                    product *= nums[i];
                }
            }
            // The first group sets best, because every product may be negative.
            if (mask == 1 || product > best) {
                best = product;
            }
        }
        return best;
    }
}
