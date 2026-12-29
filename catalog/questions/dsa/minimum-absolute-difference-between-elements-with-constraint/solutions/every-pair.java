class Solution {
    public int minAbsoluteDifference(int[] nums, int x) {
        int gap = Math.max(x, 1); // a position never pairs with itself
        int best = Integer.MAX_VALUE;
        int n = nums.length;
        for (int i = 0; i < n; i++) {
            int first = i + gap; // the first position far enough after i
            for (int j = first; j < n; j++) {
                best = Math.min(best, Math.abs(nums[i] - nums[j]));
            }
        }
        return best;
    }
}
