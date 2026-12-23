class Solution {
    public int[] quickSort(int[] nums) {
        int[] a = nums.clone();
        sortPiece(a, 0, a.length - 1);
        return a;
    }

    private void sortPiece(int[] a, int lo, int hi) {
        while (lo < hi) {
            int pivot = a[hi];
            int i = lo;
            for (int j = lo; j < hi; j++) {
                if (a[j] < pivot) {
                    swap(a, i, j);
                    i++;
                }
            }
            swap(a, i, hi);
            int before = i - lo;
            int after = hi - i;
            // Recurse into the smaller side so the depth stays near log n; loop over the larger side.
            if (before < after) {
                sortPiece(a, lo, i - 1);
                lo = i + 1;
            } else {
                sortPiece(a, i + 1, hi);
                hi = i - 1;
            }
        }
    }

    private void swap(int[] a, int i, int j) {
        int t = a[i];
        a[i] = a[j];
        a[j] = t;
    }
}
