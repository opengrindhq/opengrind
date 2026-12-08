class Solution {
    public int minimizeArrayValue(int[] nums) {
        long best = 0, total = 0;
        for (int i = 0; i < nums.length; i++) {
            total += nums[i];
            best = Math.max(best, (total + i) / (i + 1));
        }
        return (int) best;
    }
}
