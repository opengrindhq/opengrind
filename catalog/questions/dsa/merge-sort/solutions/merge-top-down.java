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
            int frontLeft = a[i];
            int frontRight = a[j];
            // On ties the left value goes first.
            if (frontLeft <= frontRight) {
                buffer[k++] = frontLeft;
                i++;
            } else {
                buffer[k++] = frontRight;
                j++;
            }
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
