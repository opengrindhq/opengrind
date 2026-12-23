class Solution {
    public int countRangeSum(int[] nums, int lower, int upper) {
        long[] prefix = new long[nums.length + 1];
        for (int i = 0; i < nums.length; i++) prefix[i + 1] = prefix[i] + nums[i];
        long[] merged = new long[prefix.length];
        return (int) countPairs(prefix, merged, 0, prefix.length, lower, upper);
    }

    private long countPairs(long[] prefix, long[] merged, int lo, int hi, long lower, long upper) {
        if (hi - lo <= 1) return 0;
        int mid = (lo + hi) >>> 1;
        long inside = countPairs(prefix, merged, lo, mid, lower, upper)
                + countPairs(prefix, merged, mid, hi, lower, upper);
        // Both halves are sorted now. For each right total, count the left totals in its window.
        // The right totals only grow, so first and past only move forward.
        long crossing = 0;
        int first = lo;
        int past = lo;
        for (int j = mid; j < hi; j++) {
            long right = prefix[j];
            long least = right - upper;
            long most = right - lower;
            while (first < mid && prefix[first] < least) first++;
            while (past < mid && prefix[past] <= most) past++;
            int matches = past - first;
            crossing += matches;
        }
        int i = lo;
        int k = mid;
        int t = lo;
        while (i < mid && k < hi) merged[t++] = prefix[i] <= prefix[k] ? prefix[i++] : prefix[k++];
        while (i < mid) merged[t++] = prefix[i++];
        while (k < hi) merged[t++] = prefix[k++];
        System.arraycopy(merged, lo, prefix, lo, hi - lo);
        return inside + crossing;
    }
}
