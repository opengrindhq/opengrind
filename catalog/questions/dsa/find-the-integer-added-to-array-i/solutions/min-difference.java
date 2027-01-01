class Solution {
    public int addedInteger(int[] nums1, int[] nums2) {
        int low1 = nums1[0], low2 = nums2[0];
        for (int i = 1; i < nums1.length; i++) {
            int value1 = nums1[i], value2 = nums2[i];
            low1 = Math.min(low1, value1);
            low2 = Math.min(low2, value2);
        }
        return low2 - low1; // the lowest value of nums1 became the lowest value of nums2
    }
}
