class Solution {
    public int minimumAddedInteger(int[] nums1, int[] nums2) {
        int[] a = nums1.clone();
        int[] b = nums2.clone();
        Arrays.sort(a);
        Arrays.sort(b);
        int n = a.length;
        int best = Integer.MAX_VALUE;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                // Delete positions i and j. The smallest value left must land on the smallest of nums2.
                int[] kept = new int[n - 2];
                int size = 0;
                for (int k = 0; k < n; k++) {
                    if (k != i && k != j) kept[size++] = a[k];
                }
                int x = b[0] - kept[0];
                int[] moved = new int[n - 2];
                for (int k = 0; k < n - 2; k++) moved[k] = kept[k] + x;
                if (Arrays.equals(moved, b)) best = Math.min(best, x);
            }
        }
        return best;
    }
}
