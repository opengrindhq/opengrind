class Solution {
    public int[] minBitwiseArray(int[] nums) {
        int[] ans = new int[nums.length];
        for (int idx = 0; idx < nums.length; idx++) {
            int p = nums[idx];
            // t is the lowest bit of p that is off. The answer clears the bit just below it.
            int t = 0;
            while (((p >> t) & 1) == 1) t++;
            ans[idx] = t == 0 ? -1 : p ^ (1 << (t - 1));
        }
        return ans;
    }
}
