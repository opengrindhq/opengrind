class Solution {
    public int getCommon(int[] nums1, int[] nums2) {
        int i = 0, j = 0;
        while (i < nums1.length && j < nums2.length) {
            int a = nums1[i], b = nums2[j];
            if (a == b) {
                return a;
            }
            // Both lists only go up, so the smaller value can't match anything left in the other list.
            if (a < b) {
                i++;
            } else {
                j++;
            }
        }
        return -1;
    }
}
