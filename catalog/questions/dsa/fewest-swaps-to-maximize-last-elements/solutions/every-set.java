import java.util.Arrays;

class Solution {
    public int minSwapsToMaximizeLast(int[] nums1, int[] nums2) {
        int n = nums1.length;
        int best = -1;
        // Each number below 2^n is one set of swaps: its bit i says whether index i is swapped.
        // A 64-bit number holds the sets of up to 62 indices, far more than this could ever finish.
        long sets = 1L << Math.min(n, 62);
        for (long chosen = 0; chosen < sets; chosen++) {
            int[] arr1 = nums1.clone(), arr2 = nums2.clone();
            int swaps = 0;
            for (int i = 0; i < Math.min(n, 62); i++) {
                if ((chosen >> i & 1) == 1) {
                    arr1[i] = nums2[i];
                    arr2[i] = nums1[i];
                    swaps++;
                }
            }
            int big1 = Arrays.stream(arr1).max().getAsInt();
            int big2 = Arrays.stream(arr2).max().getAsInt();
            boolean works = arr1[n - 1] == big1 && arr2[n - 1] == big2;
            if (works && (best < 0 || swaps < best)) best = swaps;
        }
        return best;
    }
}
