class Solution {
    public int countSubarrays(int[] nums) {
        return Math.max(0, nums.length - 4);
    }
}
