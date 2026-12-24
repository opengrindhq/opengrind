class Solution {
    public int minMoves(int[] nums) {
        int lowest = nums[0];
        long total = nums[0];
        for (int i = 1; i < nums.length; i++) {
            lowest = Math.min(lowest, nums[i]);
            total += nums[i];
        }
        // what the total would be with every element at the smallest value
        long base = (long) nums.length * lowest;
        long moves = total - base;
        return (int) moves;
    }
}
