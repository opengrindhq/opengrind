class Solution {
    public int maxDistance(int[] nums1, int[] nums2) {
        int best = 0, j = 0;
        for (int i = 0; i < nums1.length; i++) {
            int start = Math.max(j, i); // every value before j is big enough
            j = start;
            while (j < nums2.length && nums2[j] >= nums1[i]) j++;
            int distance = j - 1 - i; // j stopped one past the farthest partner
            best = Math.max(best, distance);
        }
        return best;
    }
}
