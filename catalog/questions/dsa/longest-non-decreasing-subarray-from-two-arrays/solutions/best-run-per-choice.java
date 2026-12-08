class Solution {
    public int maxNonDecreasingLength(int[] nums1, int[] nums2) {
        int ending1 = 1, ending2 = 1, best = 1;
        for (int i = 1; i < nums1.length; i++) {
            int next1 = 1, next2 = 1;
            if (nums1[i - 1] <= nums1[i]) next1 = Math.max(next1, ending1 + 1);
            if (nums2[i - 1] <= nums1[i]) next1 = Math.max(next1, ending2 + 1);
            if (nums1[i - 1] <= nums2[i]) next2 = Math.max(next2, ending1 + 1);
            if (nums2[i - 1] <= nums2[i]) next2 = Math.max(next2, ending2 + 1);
            ending1 = next1;
            ending2 = next2;
            best = Math.max(best, Math.max(ending1, ending2));
        }
        return best;
    }
}
