class Solution {
    public int largestSumAfterKNegations(int[] nums, int k) {
        Arrays.sort(nums);
        for (int i = 0; i < nums.length; i++) {
            if (nums[i] < 0 && k > 0) {
                nums[i] = -nums[i];
                k--;
            }
        }
        int sum = 0;
        int minVal = nums[0];
        for (int x : nums) {
            sum += x;
            minVal = Math.min(minVal, x);
        }
        if (k % 2 == 1) {
            sum -= 2 * minVal;
        }
        return sum;
    }
}
