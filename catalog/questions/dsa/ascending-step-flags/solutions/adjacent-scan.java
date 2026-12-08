class Solution {
    public int[] ascendingFlags(int[] nums) {
        int[] flags = new int[nums.length];
        if (nums.length > 0) flags[0] = 1;
        for (int i = 1; i < nums.length; i++) {
            flags[i] = nums[i] > nums[i - 1] ? 1 : 0;
        }
        return flags;
    }
}
