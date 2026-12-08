class Solution {
    public long minimizeSquaredGapsAfterOneInsertion(int[] nums) {
        long total = 0, widest = 0;
        for (int i = 1; i < nums.length; i++) {
            long gap = (long) nums[i] - nums[i - 1];
            total += gap * gap;
            widest = Math.max(widest, Math.abs(gap));
        }
        return total - widest * widest / 2;
    }
}
