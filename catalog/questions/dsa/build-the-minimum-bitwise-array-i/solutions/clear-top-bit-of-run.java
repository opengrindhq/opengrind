class Solution {
    public int[] minBitwiseArray(int[] nums) {
        int[] ans = new int[nums.length];
        for (int i = 0; i < nums.length; i++) {
            int p = nums[i];
            if (p % 2 == 0) {
                ans[i] = -1;
                continue;
            }
            // The first zero bit of p sits just above its run of ones at the end.
            int bit = 1;
            while ((p & bit) != 0) {
                bit <<= 1;
            }
            ans[i] = p - (bit >> 1);
        }
        return ans;
    }
}
