class Solution {
    public long numberOfPairs(int[] nums1, int[] nums2, int diff) {
        long count = 0;
        for (int i = 0; i < nums1.length; i++) {
            int earlier = nums1[i] - nums2[i];
            for (int j = i + 1; j < nums1.length; j++) {
                int later = nums1[j] - nums2[j];
                int result = earlier - later;
                if (result <= diff) count++;
            }
        }
        return count;
    }
}
