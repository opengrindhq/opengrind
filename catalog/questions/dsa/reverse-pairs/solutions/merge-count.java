class Solution {
    public int reversePairs(int[] nums) {
        int n = nums.length;
        long[] a = new long[n];
        for (int i = 0; i < n; i++) a[i] = nums[i];
        long[] merged = new long[n];
        long count = 0;
        for (int width = 1; width < n; width *= 2) {
            for (int lo = 0; lo + width < n; lo += 2 * width) {
                int mid = lo + width;
                int hi = Math.min(lo + 2 * width, n);
                // Both blocks are sorted, so j only moves forward as the left numbers grow.
                int j = mid;
                for (int i = lo; i < mid; i++) {
                    while (j < hi && a[i] > 2 * a[j]) j++;
                    int matches = j - mid;
                    count += matches;
                }
                // Merge the two sorted blocks.
                int left = lo, right = mid, k = lo;
                while (left < mid && right < hi) {
                    merged[k++] = a[left] <= a[right] ? a[left++] : a[right++];
                }
                while (left < mid) merged[k++] = a[left++];
                while (right < hi) merged[k++] = a[right++];
                for (int t = lo; t < hi; t++) a[t] = merged[t];
            }
        }
        return (int) count;
    }
}
