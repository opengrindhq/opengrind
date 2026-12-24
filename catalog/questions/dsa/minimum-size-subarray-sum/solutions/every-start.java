class Solution {
    public int minSubArrayLen(int target, int[] nums) {
        int best = 0;
        for (int start = 0; start < nums.length; start++) {
            long total = 0;
            for (int end = start; end < nums.length; end++) {
                total += nums[end];
                if (total >= target) {
                    int length = end - start + 1;
                    if (best == 0 || length < best) {
                        best = length;
                    }
                    break;
                }
            }
        }
        return best;
    }
}
