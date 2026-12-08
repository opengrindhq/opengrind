class Solution {
    public int reversePairs(int[] nums) {
        int n = nums.length;
        long[] a = new long[n];
        for (int i = 0; i < n; i++) a[i] = nums[i];
        long[] buf = new long[n];
        long count = 0;
        for (int width = 1; width < n; width *= 2) {
            for (int lo = 0; lo + width < n; lo += 2 * width) {
                int mid = lo + width;
                int hi = Math.min(lo + 2 * width, n);
                // Both halves are sorted: count the qualifying right numbers for each left number.
                int j = mid;
                for (int i = lo; i < mid; i++) {
                    while (j < hi && a[i] > 2 * a[j]) j++;
                    count += j - mid;
                }
                // Merge the two sorted halves.
                int p = lo, q = mid, k = lo;
                while (p < mid && q < hi) {
                    buf[k++] = a[p] <= a[q] ? a[p++] : a[q++];
                }
                while (p < mid) buf[k++] = a[p++];
                while (q < hi) buf[k++] = a[q++];
                for (int t = lo; t < hi; t++) a[t] = buf[t];
            }
        }
        return (int) count;
    }
}
