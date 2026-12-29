class Solution {
    public int getMinDistance(int[] nums, int target, int start) {
        int best = Integer.MAX_VALUE;
        for (int i = 0; i < nums.length; i++) {
            if (nums[i] == target) {
                int distance = Math.abs(i - start);
                best = Math.min(best, distance);
            }
        }
        return best;
    }
}
