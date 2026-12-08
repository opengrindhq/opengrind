class Solution {
    public int longestSubarray(int[] nums) {
        int top = Integer.MIN_VALUE;
        for (int x : nums) top = Math.max(top, x);
        int best = 0, run = 0;
        for (int x : nums) {
            run = (x == top) ? run + 1 : 0;
            best = Math.max(best, run);
        }
        return best;
    }
}
