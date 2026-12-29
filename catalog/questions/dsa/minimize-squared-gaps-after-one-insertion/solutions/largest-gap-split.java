class Solution {
    public long minimizeSquaredGapsAfterOneInsertion(int[] nums) {
        long total = 0, widest = 0;
        for (int i = 1; i < nums.length; i++) {
            int left = nums[i - 1], right = nums[i];
            long gap = Math.abs(right - left);
            long square = gap * gap;
            total += square;
            widest = Math.max(widest, gap);
        }
        // Cutting a gap in the middle saves half its square, rounded down, so the widest gap saves the most.
        long saving = widest * widest / 2;
        return total - saving;
    }
}
