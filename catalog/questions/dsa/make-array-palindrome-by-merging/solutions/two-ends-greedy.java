class Solution {
    public int minMerges(int[] arr) {
        int n = arr.length;
        long[] a = new long[n];
        for (int k = 0; k < n; k++) a[k] = arr[k];
        int i = 0, j = n - 1, ops = 0;
        while (i < j) {
            long first = a[i], last = a[j];
            if (first == last) {
                i++;
                j--;
            } else if (first < last) {
                a[i + 1] += first;
                i++;
                ops++;
            } else {
                a[j - 1] += last;
                j--;
                ops++;
            }
        }
        return ops;
    }
}
