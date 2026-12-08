class Solution {
    public int waysToSplit(int[] nums) {
        final long MOD = 1_000_000_007L;
        int n = nums.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) {
            prefix[i + 1] = prefix[i] + nums[i];
        }
        long total = prefix[n];
        long ways = 0;
        for (int a = 1; a < n - 1; a++) {
            // Valid middle cuts b: 2 * prefix[b] >= 2 * prefix[a] and 2 * prefix[b] <= total + prefix[a].
            int low = Math.max(a + 1, firstAtLeast(prefix, 2 * prefix[a]));
            int high = Math.min(n - 1, countAtMost(prefix, (total + prefix[a]) / 2) - 1);
            if (low <= high) {
                ways = (ways + (high - low + 1)) % MOD;
            }
        }
        return (int) ways;
    }

    private int firstAtLeast(long[] values, long target) {
        int lo = 0, hi = values.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (values[mid] >= target) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return lo;
    }

    private int countAtMost(long[] values, long target) {
        int lo = 0, hi = values.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (values[mid] <= target) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    }
}
