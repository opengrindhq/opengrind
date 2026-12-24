class Solution {
    public double findMaxAverage(int[] nums, int k) {
        long window = 0;
        for (int i = 0; i < k; i++) window += nums[i];
        long best = window;
        for (int i = k; i < nums.length; i++) {
            int entering = nums[i];
            int leaving = nums[i - k];
            window += entering - leaving;
            best = Math.max(best, window);
        }
        return (double) best / k;
    }
}
