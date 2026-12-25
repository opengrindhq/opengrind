class Solution {
    // Reads the digits from the back, so leading zeros never appear.
    private long reverse(long x) {
        long reversed = 0;
        while (x > 0) {
            reversed = reversed * 10 + x % 10;
            x /= 10;
        }
        return reversed;
    }

    public int countNicePairs(int[] nums) {
        final long MOD = 1000000007L;
        long total = 0;
        int n = nums.length;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                long left = nums[i] + reverse(nums[j]);
                long right = nums[j] + reverse(nums[i]);
                if (left == right) total++;
            }
        }
        return (int) (total % MOD);
    }
}
