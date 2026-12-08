class Solution {
    public int minSwap(int[] nums1, int[] nums2) {
        int n = nums1.length;
        int noSwap = 0;
        int swap = 1;
        int inf = 1_000_000_000;

        for (int i = 1; i < n; i++) {
            int newNoSwap = inf;
            int newSwap = inf;

            if (nums1[i - 1] < nums1[i] && nums2[i - 1] < nums2[i]) {
                newNoSwap = Math.min(newNoSwap, noSwap);
                newSwap = Math.min(newSwap, swap + 1);
            }

            if (nums1[i - 1] < nums2[i] && nums2[i - 1] < nums1[i]) {
                newNoSwap = Math.min(newNoSwap, swap);
                newSwap = Math.min(newSwap, noSwap + 1);
            }

            noSwap = newNoSwap;
            swap = newSwap;
        }

        return Math.min(noSwap, swap);
    }
}
