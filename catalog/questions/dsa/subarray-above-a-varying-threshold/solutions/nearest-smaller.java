class Solution {
    public int validSubarraySize(int[] nums, int threshold) {
        int n = nums.length;
        // left[i]: nearest position to the left holding a smaller value, or -1.
        // right[i]: nearest position to the right holding a value no larger than nums[i], or n.
        int[] left = new int[n];
        int[] right = new int[n];
        Arrays.fill(right, n);
        int[] stack = new int[n];
        int top = 0;
        for (int i = 0; i < n; i++) {
            while (top > 0 && nums[stack[top - 1]] >= nums[i]) {
                right[stack[--top]] = i;
            }
            left[i] = top > 0 ? stack[top - 1] : -1;
            stack[top++] = i;
        }
        for (int i = 0; i < n; i++) {
            long size = right[i] - left[i] - 1;
            if ((long) nums[i] * size > threshold) {
                return (int) size;
            }
        }
        return -1;
    }
}
