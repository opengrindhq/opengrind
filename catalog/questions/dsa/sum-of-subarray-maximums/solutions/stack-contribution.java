class Solution {
    public long sumOfMaximums(int[] nums) {
        int n = nums.length;
        int[] left = new int[n];
        int[] right = new int[n];
        int[] stack = new int[n];
        int top = 0;
        for (int i = 0; i < n; i++) {
            while (top > 0 && nums[stack[top - 1]] < nums[i]) top--;
            left[i] = i - (top > 0 ? stack[top - 1] : -1);
            stack[top++] = i;
        }
        top = 0;
        for (int i = n - 1; i >= 0; i--) {
            while (top > 0 && nums[stack[top - 1]] <= nums[i]) top--;
            right[i] = (top > 0 ? stack[top - 1] : n) - i;
            stack[top++] = i;
        }
        long total = 0;
        for (int i = 0; i < n; i++) total += (long) nums[i] * left[i] * right[i];
        return total;
    }
}
