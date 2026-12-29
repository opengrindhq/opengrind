class Solution {
    public long minOperations(int[] a, int[] b) {
        Arrays.sort(a);
        Arrays.sort(b);
        int n = a.length;
        // before[k]: gaps of the entries before a[k]. after[k]: gaps of those after it.
        long[] before = new long[n + 1];
        long[] after = new long[n + 1];
        for (int i = 0; i < n; i++) {
            long gap = Math.abs((long) a[i] - b[i]);
            before[i + 1] = before[i] + gap;
        }
        for (int j = n - 2; j >= 0; j--) {
            int right = j + 1;
            long gap = Math.abs((long) a[right] - b[right + 1]);
            after[j] = after[right] + gap;
        }
        long best = Long.MAX_VALUE;
        for (int k = 0; k < n; k++) {
            int source = a[k], small = b[k], large = b[k + 1];
            long spread = Math.max(source, large) - Math.min(source, small);
            long total = before[k] + spread + after[k];
            best = Math.min(best, total);
        }
        return best + 1;
    }
}
