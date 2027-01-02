class Solution {
    public int sumIndicesWithKSetBits(int[] nums, int k) {
        int total = 0;
        for (int i = 0; i < nums.length; i++) {
            int ones = Integer.bitCount(i);
            if (ones == k) {
                total += nums[i];
            }
        }
        return total;
    }
}
