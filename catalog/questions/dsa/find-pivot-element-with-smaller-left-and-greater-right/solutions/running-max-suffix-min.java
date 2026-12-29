import java.util.Arrays;

class Solution {
    public int findPivot(int[] nums) {
        int n = nums.length;
        // Smallest value at or after each index. The extra slot at n stands for an empty right side.
        int[] suffixMin = new int[n + 1];
        Arrays.fill(suffixMin, Integer.MAX_VALUE);
        for (int j = n - 1; j >= 0; j--) {
            suffixMin[j] = Math.min(nums[j], suffixMin[j + 1]);
        }
        int leftMax = -1; // an empty left side passes, since every value is at least 0
        for (int i = 0; i < n; i++) {
            int x = nums[i];
            int rightMin = suffixMin[i + 1];
            if (leftMax < x && x < rightMin) {
                return x;
            }
            leftMax = Math.max(leftMax, x);
        }
        return -1;
    }
}
