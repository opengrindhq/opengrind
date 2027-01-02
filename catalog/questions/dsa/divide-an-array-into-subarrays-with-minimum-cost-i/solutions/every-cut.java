class Solution {
    public int minimumCost(int[] nums) {
        int n = nums.length;
        int best = Integer.MAX_VALUE;
        for (int i = 1; i < n - 1; i++) {      // where the second piece starts
            for (int j = i + 1; j < n; j++) {  // where the third piece starts
                int total = nums[0] + nums[i] + nums[j];
                best = Math.min(best, total);
            }
        }
        return best;
    }
}
