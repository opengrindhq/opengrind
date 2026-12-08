class Solution {
    public int minOperations(int[] nums, int k) {
        int diff = k;
        for (int x : nums) diff ^= x;
        return Integer.bitCount(diff);
    }
}
