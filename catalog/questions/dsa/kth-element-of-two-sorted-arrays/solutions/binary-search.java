class Solution {
    public int kthElement(int[] a, int[] b, int k) {
        if (a.length > b.length) {
            int[] swap = a;
            a = b;
            b = swap;
        }
        int m = a.length, n = b.length;
        int low = Math.max(0, k - n), high = Math.min(k, m);
        while (low < high) {
            int i = (low + high) / 2;
            if (a[i] < b[k - i - 1]) low = i + 1;
            else high = i;
        }
        int i = low, j = k - i;
        int best = -1;
        if (i > 0) best = a[i - 1];
        if (j > 0) best = Math.max(best, b[j - 1]);
        return best;
    }
}
