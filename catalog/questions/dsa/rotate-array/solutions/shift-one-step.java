class Solution {
    public void rotate(int[] nums, int k) {
        int n = nums.length;
        for (int move = 1; move <= k; move++) {
            int value = nums[n - 1];  // the last value
            for (int i = n - 1; i > 0; i--) {
                nums[i] = nums[i - 1];  // every other value slides one place along
            }
            nums[0] = value;
        }
    }
}
