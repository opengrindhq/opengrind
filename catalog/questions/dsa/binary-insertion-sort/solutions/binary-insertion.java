class Solution {
    public int[] binaryInsertionSort(int[] values) {
        int[] a = values.clone();
        for (int i = 1; i < a.length; i++) {
            int x = a[i];
            int lo = 0, hi = i;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                if (a[mid] <= x) lo = mid + 1;
                else hi = mid;
            }
            System.arraycopy(a, lo, a, lo + 1, i - lo);
            a[lo] = x;
        }
        return a;
    }
}
