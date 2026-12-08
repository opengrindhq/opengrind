class Solution {
    public int minMoves(int[] nums) {
        long total = 0;
        int lowest = Integer.MAX_VALUE;
        for (int x : nums) {
            total += x;
            lowest = Math.min(lowest, x);
        }
        return (int) (total - (long) nums.length * lowest);
    }
}
