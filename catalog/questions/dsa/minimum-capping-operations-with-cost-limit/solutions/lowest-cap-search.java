class Solution {
    public int minCappingOperations(int[] values, int limit) {
        int[] a = values.clone();
        Arrays.sort(a);
        int n = a.length;
        if (a[0] == a[n - 1]) return 0;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + a[i];
        long low = a[0], cap = a[n - 1];
        int ops = 0;
        while (cap > low) {
            long top = totalAfterCap(a, prefix, cap);
            long lo = 1, hi = cap - 1;
            while (lo < hi) {
                long mid = (lo + hi) / 2;
                if (totalAfterCap(a, prefix, mid) >= top - limit) hi = mid;
                else lo = mid + 1;
            }
            cap = lo;
            ops++;
        }
        return ops;
    }

    private static long totalAfterCap(int[] a, long[] prefix, long x) {
        int lo = 0, hi = a.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (a[mid] <= x) lo = mid + 1;
            else hi = mid;
        }
        return prefix[lo] + x * (a.length - lo);
    }
}
