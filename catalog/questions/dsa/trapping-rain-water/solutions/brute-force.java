class Solution {
    public int trap(int[] height) {
        int n = height.length;
        int total = 0;
        for (int i = 0; i < n; i++) {
            // Both scans include column i itself, so the level is never below height[i]
            // and no clamping at zero is needed.
            int leftMax = 0;
            for (int j = 0; j <= i; j++) {
                leftMax = Math.max(leftMax, height[j]);
            }
            int rightMax = 0;
            for (int j = i; j < n; j++) {
                rightMax = Math.max(rightMax, height[j]);
            }
            int level = Math.min(leftMax, rightMax);
            int water = level - height[i];
            total += water;
        }
        return total;
    }
}
