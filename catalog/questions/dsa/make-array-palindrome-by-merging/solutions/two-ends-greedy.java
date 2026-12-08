class Solution {
    public int minMerges(int[] arr) {
        int n = arr.length;
        long[] a = new long[n];
        for (int k = 0; k < n; k++) a[k] = arr[k];
        int i = 0, j = n - 1, ops = 0;
        while (i < j) {
            if (a[i] == a[j]) {
                i++;
                j--;
            } else if (a[i] < a[j]) {
                a[i + 1] += a[i];
                i++;
                ops++;
            } else {
                a[j - 1] += a[j];
                j--;
                ops++;
            }
        }
        return ops;
    }
}
