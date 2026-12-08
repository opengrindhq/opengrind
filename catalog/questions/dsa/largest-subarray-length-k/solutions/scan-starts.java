class Solution {
    public int[] largestSubarray(int[] nums, int k) {
        int n = nums.length;
        int best = 0;
        for (int i = 1; i <= n - k; i++) {
            if (nums[i] > nums[best]) best = i;
        }
        return Arrays.copyOfRange(nums, best, best + k);
    }
}
