class Solution {
    public long sumOfMaximums(int[] nums) {
        int n = nums.length;
        // left[i]: how many starts nums[i] can use, back to the nearest value at least as large.
        // right[i]: how many ends it can use, on to the nearest strictly larger value.
        // The tie rule gives each piece exactly one owner: its leftmost largest value.
        int[] left = new int[n];
        int[] right = new int[n];
        int[] stack = new int[n];
        int top = 0;
        for (int i = 0; i < n; i++) {
            while (top > 0 && nums[stack[top - 1]] < nums[i]) top--;
            int before = top > 0 ? stack[top - 1] : -1;
            stack[top++] = i;
            int starts = i - before;
            left[i] = starts;
        }
        top = 0;
        for (int i = n - 1; i >= 0; i--) {
            while (top > 0 && nums[stack[top - 1]] <= nums[i]) top--;
            int after = top > 0 ? stack[top - 1] : n;
            stack[top++] = i;
            int ends = after - i;
            right[i] = ends;
        }
        long total = 0;
        for (int k = 0; k < n; k++) {
            long pieces = (long) left[k] * right[k];  // any of its starts with any of its ends
            long added = nums[k] * pieces;
            total += added;
        }
        return total;
    }
}
