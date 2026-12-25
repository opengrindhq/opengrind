class Solution {
    public int minSwap(int[] nums1, int[] nums2) {
        int n = nums1.length;
        int kept = 0;
        int swapped = 1;
        int inf = 1_000_000_000;

        for (int i = 1; i < n; i++) {
            boolean straight = nums1[i - 1] < nums1[i] && nums2[i - 1] < nums2[i];
            boolean crossed = nums1[i - 1] < nums2[i] && nums2[i - 1] < nums1[i];
            int newKept = inf;
            int newSwapped = inf;

            if (straight) {
                newKept = Math.min(newKept, kept);
                newSwapped = Math.min(newSwapped, swapped + 1);
            }

            if (crossed) {
                newKept = Math.min(newKept, swapped);
                newSwapped = Math.min(newSwapped, kept + 1);
            }

            kept = newKept;
            swapped = newSwapped;
        }

        return Math.min(kept, swapped);
    }
}
