class Solution {
    public int longestEqualSubarray(int[] nums, int k) {
        int best = 0;
        for (int start = 0; start < nums.length; start++) {
            int value = nums[start];
            int deleted = 0;
            for (int end = start; end < nums.length; end++) {
                if (nums[end] != value) {
                    deleted++;
                    if (deleted > k) break;
                }
                int kept = end - start + 1 - deleted;
                best = Math.max(best, kept);
            }
        }
        return best;
    }
}
