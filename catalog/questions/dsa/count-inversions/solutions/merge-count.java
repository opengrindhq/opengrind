class Solution {
    public long countInversions(int[] nums) {
        int n = nums.length;
        int[] a = nums.clone();
        int[] buf = new int[n];
        long count = 0;
        for (int width = 1; width < n; width *= 2) {
            for (int lo = 0; lo < n; lo += 2 * width) {
                int mid = Math.min(lo + width, n);
                int hi = Math.min(lo + 2 * width, n);
                int i = lo, j = mid, k = lo;
                while (i < mid && j < hi) {
                    if (a[i] <= a[j]) {
                        buf[k++] = a[i++];
                    } else {
                        buf[k++] = a[j++];
                        int waiting = mid - i;  // sorted run: a[i] and every value after it is bigger
                        count += waiting;
                    }
                }
                while (i < mid) buf[k++] = a[i++];
                while (j < hi) buf[k++] = a[j++];
            }
            int[] t = a;
            a = buf;
            buf = t;
        }
        return count;
    }
}
