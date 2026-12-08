class Solution {
    public int maxWidthRamp(int[] nums) {
        int[] starts = new int[nums.length];
        int top = 0;
        for (int i = 0; i < nums.length; i++) {
            if (top == 0 || nums[i] < nums[starts[top - 1]]) {
                starts[top++] = i;
            }
        }
        int best = 0;
        for (int j = nums.length - 1; j >= 0; j--) {
            while (top > 0 && nums[starts[top - 1]] <= nums[j]) {
                best = Math.max(best, j - starts[--top]);
            }
        }
        return best;
    }
}
