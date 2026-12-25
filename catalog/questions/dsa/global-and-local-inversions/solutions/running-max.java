class Solution {
    public boolean isIdealPermutation(int[] nums) {
        int largestSoFar = -1;
        for (int i = 0; i + 2 < nums.length; i++) {
            largestSoFar = Math.max(largestSoFar, nums[i]);
            int later = nums[i + 2];
            // Every value up to i is at least two places before `later`, so a bigger one there is
            // out of order with it and is not its neighbour.
            if (largestSoFar > later) {
                return false;
            }
        }
        return true;
    }
}
