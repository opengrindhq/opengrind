class Solution {
    public int maxDistance(int[] nums1, int[] nums2) {
        int best = 0, j = 0;
        for (int i = 0; i < nums1.length; i++) {
            j = Math.max(j, i);
            while (j < nums2.length && nums2[j] >= nums1[i]) j++;
            best = Math.max(best, j - 1 - i);
        }
        return best;
    }
}
