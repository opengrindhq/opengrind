class Solution {
    public int[] mergeSort(int[] nums) {
        int[] result = nums.clone();
        sortRange(result, new int[nums.length], 0, nums.length);
        return result;
    }

    private void sortRange(int[] a, int[] buffer, int lo, int hi) {
        if (hi - lo <= 1) {
            return;
        }
        int mid = (lo + hi) / 2;
        sortRange(a, buffer, lo, mid);
        sortRange(a, buffer, mid, hi);
        int i = lo, j = mid, k = lo;
        while (i < mid && j < hi) {
            buffer[k++] = a[i] <= a[j] ? a[i++] : a[j++];
        }
        while (i < mid) {
            buffer[k++] = a[i++];
        }
        while (j < hi) {
            buffer[k++] = a[j++];
        }
        for (int t = lo; t < hi; t++) {
            a[t] = buffer[t];
        }
    }
}
