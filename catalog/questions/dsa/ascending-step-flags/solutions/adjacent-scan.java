class Solution {
    public int[] ascendingFlags(int[] nums) {
        int[] flags = new int[nums.length];
        if (nums.length > 0) flags[0] = 1;
        for (int i = 1; i < nums.length; i++) {
            int before = nums[i - 1];
            int flag = nums[i] > before ? 1 : 0;
            flags[i] = flag;
        }
        return flags;
    }
}
