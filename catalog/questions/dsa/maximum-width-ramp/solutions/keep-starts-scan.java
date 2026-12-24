class Solution {
    public int maxWidthRamp(int[] nums) {
        int[] starts = new int[nums.length];
        int top = 0;
        for (int p = 0; p < nums.length; p++) {
            // A position is a useful start only if it is lower than everything before it.
            if (top == 0 || nums[p] < nums[starts[top - 1]]) {
                starts[top++] = p;
            }
        }
        int best = 0;
        for (int q = nums.length - 1; q >= 0; q--) {
            while (top > 0 && nums[starts[top - 1]] <= nums[q]) {
                int start = starts[--top];  // every later q is closer to it, so it is done
                int spread = q - start;
                best = Math.max(best, spread);
            }
        }
        return best;
    }
}
