class Solution {
    public int countRangeSum(int[] nums, int lower, int upper) {
        long[] prefix = new long[nums.length + 1];
        for (int i = 0; i < nums.length; i++) prefix[i + 1] = prefix[i] + nums[i];
        long[] scratch = new long[prefix.length];
        return (int) countPairs(prefix, scratch, 0, prefix.length, lower, upper);
    }

    private long countPairs(long[] a, long[] scratch, int lo, int hi, long lower, long upper) {
        if (hi - lo <= 1) return 0;
        int mid = (lo + hi) >>> 1;
        long count = countPairs(a, scratch, lo, mid, lower, upper)
                + countPairs(a, scratch, mid, hi, lower, upper);
        // Both halves are sorted now. For each right total, count the left totals in its window.
        int from = lo;
        int to = lo;
        for (int j = mid; j < hi; j++) {
            while (from < mid && a[from] < a[j] - upper) from++;
            while (to < mid && a[to] <= a[j] - lower) to++;
            count += to - from;
        }
        int i = lo;
        int k = mid;
        int t = lo;
        while (i < mid && k < hi) scratch[t++] = a[i] <= a[k] ? a[i++] : a[k++];
        while (i < mid) scratch[t++] = a[i++];
        while (k < hi) scratch[t++] = a[k++];
        System.arraycopy(scratch, lo, a, lo, hi - lo);
        return count;
    }
}
