class Solution {
    public int maxNonDecreasingLength(int[] nums1, int[] nums2) {
        // Longest run ending at the current position on the value from nums1, and on the value from nums2.
        int ending1 = 1, ending2 = 1, best = 1;
        int[] lengths = new int[2];
        for (int i = 1; i < nums1.length; i++) {
            int before1 = nums1[i - 1], before2 = nums2[i - 1];
            for (int row = 0; row < 2; row++) {
                int value = row == 0 ? nums1[i] : nums2[i];
                // A value above this one can't come before it, so it passes on no run.
                int from1 = before1 <= value ? ending1 : 0;
                int from2 = before2 <= value ? ending2 : 0;
                int earlier = Math.max(from1, from2);
                int length = earlier + 1;
                best = Math.max(best, length);
                lengths[row] = length;
            }
            // Only now: both new lengths needed both old ones.
            ending1 = lengths[0];
            ending2 = lengths[1];
        }
        return best;
    }
}
