class Solution {
    public int findValueOfPartition(int[] nums) {
        int best = Integer.MAX_VALUE;
        for (int i = 0; i < nums.length - 1; i++) {
            for (int j = i + 1; j < nums.length; j++) {
                int low = Math.min(nums[i], nums[j]);
                int high = Math.max(nums[i], nums[j]);
                int gap = high - low;
                best = Math.min(best, gap);
            }
        }
        return best;
    }
}
