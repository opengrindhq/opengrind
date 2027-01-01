class Solution {
    public int maxDistance(int[] nums1, int[] nums2) {
        int best = 0;
        for (int i = 0; i < nums1.length; i++) {
            int farthest = -1; // no partner found yet
            for (int j = i; j < nums2.length; j++) {
                if (nums1[i] <= nums2[j]) farthest = j;
            }
            int distance = farthest - i;
            best = Math.max(best, distance);
        }
        return best;
    }
}
