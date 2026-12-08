class Solution {
    public int minArrayLength(int[] nums, int k) {
        for (int x : nums) {
            if (x == 0) return 1;
        }
        int groups = 1;
        long product = nums[0];
        for (int i = 1; i < nums.length; i++) {
            if (product * nums[i] <= k) {
                product *= nums[i];
            } else {
                groups++;
                product = nums[i];
            }
        }
        return groups;
    }
}
