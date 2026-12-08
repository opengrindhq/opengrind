class Solution {
    public int getMinDistance(int[] nums, int target, int start) {
        int best = Integer.MAX_VALUE;
        for (int i = 0; i < nums.length; i++) {
            if (nums[i] == target) {
                best = Math.min(best, Math.abs(i - start));
            }
        }
        return best;
    }
}
