class Solution {
    public int minimumSubarrayLength(int[] nums, int k) {
        int best = -1;
        for (int start = 0; start < nums.length; start++) {
            int value = 0;
            for (int end = start; end < nums.length; end++) {
                value |= nums[end];
                if (value >= k) {
                    int length = end - start + 1;
                    if (best == -1 || length < best) best = length;
                    break;
                }
            }
        }
        return best;
    }
}
