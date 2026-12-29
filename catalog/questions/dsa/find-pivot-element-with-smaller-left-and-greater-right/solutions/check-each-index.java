class Solution {
    public int findPivot(int[] nums) {
        int n = nums.length;
        for (int i = 0; i < n; i++) {
            int x = nums[i];
            int leftMax = -1;  // an empty left side passes, since every value is at least 0
            for (int j = 0; j < i; j++) {
                leftMax = Math.max(leftMax, nums[j]);
            }
            int rightMin = Integer.MAX_VALUE;  // an empty right side passes
            for (int j = i + 1; j < n; j++) {
                rightMin = Math.min(rightMin, nums[j]);
            }
            if (leftMax < x && x < rightMin) {
                return x;
            }
        }
        return -1;
    }
}
