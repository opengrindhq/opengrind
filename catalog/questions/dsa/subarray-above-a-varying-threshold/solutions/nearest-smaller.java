class Solution {
    public int validSubarraySize(int[] nums, int threshold) {
        int n = nums.length;
        // left[i]: nearest position to the left holding a smaller value, or -1.
        // right[i]: nearest position to the right holding a value no larger than nums[i], or n.
        int[] left = new int[n];
        int[] right = new int[n];
        Arrays.fill(right, n);
        int[] stack = new int[n];  // positions still waiting for their right stop
        int top = 0;  // how many positions are on the stack
        for (int i = 0; i < n; i++) {
            while (top > 0 && nums[stack[top - 1]] >= nums[i]) {
                int done = stack[--top];
                right[done] = i;
            }
            int below = top > 0 ? stack[top - 1] : -1;
            stack[top++] = i;
            left[i] = below;
        }
        // Between its two stops every value is at least nums[low], so nums[low] is the smallest value there.
        for (int low = 0; low < n; low++) {
            int start = left[low] + 1;
            int end = right[low] - 1;
            int size = end - start + 1;
            long product = (long) nums[low] * size;
            if (product > threshold) {
                return size;
            }
        }
        return -1;
    }
}
