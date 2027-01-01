class Solution {
    public int[] ascendingFlags(int[] nums) {
        // shifted[i] is the element before nums[i]. Its first value is only a filler.
        int[] shifted = nums.clone();
        for (int i = 1; i < nums.length; i++) shifted[i] = nums[i - 1];
        int[] flags = new int[nums.length];
        if (nums.length > 0) flags[0] = 1;
        for (int i = 1; i < nums.length; i++) {
            int before = shifted[i];
            int flag = nums[i] > before ? 1 : 0;
            flags[i] = flag;
        }
        return flags;
    }
}
