class Solution {
    public int findPivotElement(int[] nums) {
        int n = nums.length;
        // suffixMin[j] is the smallest value from index j to the end. The extra slot stands for "nothing after".
        int[] suffixMin = new int[n + 1];
        suffixMin[n] = Integer.MAX_VALUE;
        for (int j = n - 1; j >= 0; j--) {
            int nextMin = suffixMin[j + 1]; // smallest value after index j
            suffixMin[j] = Math.min(nums[j], nextMin);
        }
        int leftMax = Integer.MIN_VALUE; // biggest value before index i
        for (int i = 0; i < n; i++) {
            int x = nums[i];
            int rightMin = suffixMin[i + 1]; // smallest value after index i
            if (leftMax < x && x < rightMin) return i;
            leftMax = Math.max(leftMax, x);
        }
        return -1;
    }
}
