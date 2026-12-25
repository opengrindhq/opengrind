class Solution {
    public int xorAllNums(int[] nums1, int[] nums2) {
        int result = 0;
        for (int a : nums1) {
            for (int b : nums2) result ^= a ^ b;
        }
        return result;
    }
}
