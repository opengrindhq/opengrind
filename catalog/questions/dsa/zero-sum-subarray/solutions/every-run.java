class Solution {
    public boolean hasZeroSumSubarray(int[] nums) {
        for (int start = 0; start < nums.length; start++) {
            long total = 0;
            for (int end = start; end < nums.length; end++) {
                total += nums[end];  // the sum of the block from start to end
                if (total == 0) return true;
            }
        }
        return false;
    }
}
