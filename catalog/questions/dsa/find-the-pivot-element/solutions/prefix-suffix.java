class Solution {
    public int findPivotElement(int[] nums) {
        int n = nums.length;
        int[] suffixMin = new int[n + 1];
        suffixMin[n] = Integer.MAX_VALUE;
        for (int i = n - 1; i >= 0; i--) suffixMin[i] = Math.min(nums[i], suffixMin[i + 1]);
        int leftMax = Integer.MIN_VALUE;
        for (int i = 0; i < n; i++) {
            if (leftMax < nums[i] && nums[i] < suffixMin[i + 1]) return i;
            leftMax = Math.max(leftMax, nums[i]);
        }
        return -1;
    }
}
