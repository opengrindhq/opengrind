class Solution {
    public int subsetXORSum(int[] nums) {
        int half = 1 << (nums.length - 1);  // half the number of subsets
        int combined = 0;
        for (int x : nums) {
            combined |= x;
        }
        return combined * half;
    }
}
