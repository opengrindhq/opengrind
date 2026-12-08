class Solution {
    public boolean isIdealPermutation(int[] nums) {
        int largestSoFar = -1;
        for (int i = 0; i + 2 < nums.length; i++) {
            largestSoFar = Math.max(largestSoFar, nums[i]);
            // A value two or more places before this one that is bigger means a non-neighbour inversion.
            if (largestSoFar > nums[i + 2]) {
                return false;
            }
        }
        return true;
    }
}
