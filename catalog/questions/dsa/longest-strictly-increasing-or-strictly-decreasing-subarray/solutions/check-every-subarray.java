class Solution {
    public int longestMonotonicSubarray(int[] nums) {
        int best = 1; // a single value is always a steady stretch
        for (int start = 0; start < nums.length; start++) {
            for (int end = start + 1; end < nums.length; end++) {
                int length = end - start + 1;
                boolean allRise = true, allFall = true;
                for (int k = start + 1; k <= end; k++) {
                    if (nums[k] <= nums[k - 1]) allRise = false;
                    if (nums[k] >= nums[k - 1]) allFall = false;
                }
                boolean steady = allRise || allFall;
                if (steady) best = Math.max(best, length);
            }
        }
        return best;
    }
}
