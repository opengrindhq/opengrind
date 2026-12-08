class Solution {
    public int sumIndicesWithKSetBits(int[] nums, int k) {
        int total = 0;
        for (int i = 0; i < nums.length; i++) {
            if (Integer.bitCount(i) == k) {
                total += nums[i];
            }
        }
        return total;
    }
}
