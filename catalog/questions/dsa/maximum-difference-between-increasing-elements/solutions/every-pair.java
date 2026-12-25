class Solution {
    public int maximumDifference(int[] nums) {
        int best = -1;
        int n = nums.length;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int difference = nums[j] - nums[i];
                if (difference > 0) {  // nums[i] < nums[j]
                    best = Math.max(best, difference);
                }
            }
        }
        return best;
    }
}
