class Solution {
    public long maxAlternatingSum(int[] nums) {
        return choose(nums, -1, 1, 0);
    }

    // The best score reachable from this choice, whose last pick was nums[last] (-1 for no picks).
    private long choose(int[] nums, int last, int sign, long score) {
        long best = score;  // stop here, with no more picks
        for (int i = last + 1; i < nums.length; i++) {
            int picked = sign * nums[i];  // added when sign is 1, taken away when it is -1
            best = Math.max(best, choose(nums, i, -sign, score + picked));
        }
        return best;
    }
}
