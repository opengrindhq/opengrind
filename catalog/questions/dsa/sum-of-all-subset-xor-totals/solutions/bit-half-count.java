class Solution {
    public int subsetXORSum(int[] nums) {
        int combined = 0;
        for (int x : nums) {
            combined |= x;
        }
        return combined * (1 << (nums.length - 1));
    }
}
