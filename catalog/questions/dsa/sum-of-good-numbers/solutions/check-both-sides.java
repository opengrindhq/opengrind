class Solution {
    public int sumOfGoodNumbers(int[] nums, int k) {
        int n = nums.length;
        int total = 0;
        for (int i = 0; i < n; i++) {
            boolean beforeOk = i - k < 0 || nums[i] > nums[i - k];
            boolean afterOk = i + k >= n || nums[i] > nums[i + k];
            if (beforeOk && afterOk) total += nums[i];
        }
        return total;
    }
}
