class Solution {
    public int xorAllNums(int[] nums1, int[] nums2) {
        int result = 0;
        if (nums2.length % 2 == 1) {
            for (int a : nums1) result ^= a;
        }
        if (nums1.length % 2 == 1) {
            for (int b : nums2) result ^= b;
        }
        return result;
    }
}
