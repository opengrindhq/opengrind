class Solution {
    public int partitionDisjoint(int[] nums) {
        int n = nums.length;
        // Try each left length in turn, and measure the left and right parts from scratch.
        for (int k = 1; k < n; k++) {
            int leftMax = nums[0];
            for (int j = 1; j < k; j++) leftMax = Math.max(leftMax, nums[j]);
            int rightMin = nums[k];
            for (int j = k + 1; j < n; j++) rightMin = Math.min(rightMin, nums[j]);
            if (leftMax <= rightMin) return k;
        }
        return n;
    }
}
