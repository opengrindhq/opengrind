class Solution {
    public int findPivot(int[] nums) {
        int n = nums.length;
        int[] suffixMin = new int[n + 1];
        suffixMin[n] = Integer.MAX_VALUE;
        for (int i = n - 1; i >= 0; i--) {
            suffixMin[i] = Math.min(nums[i], suffixMin[i + 1]);
        }
        int leftMax = -1;
        for (int i = 0; i < n; i++) {
            int x = nums[i];
            if (leftMax < x && x < suffixMin[i + 1]) {
                return x;
            }
            leftMax = Math.max(leftMax, x);
        }
        return -1;
    }
}
