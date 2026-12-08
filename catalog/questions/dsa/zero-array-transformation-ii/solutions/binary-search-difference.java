class Solution {
    public int minZeroArray(int[] nums, int[][] queries) {
        int n = nums.length;
        int q = queries.length;
        if (zeroedAfter(nums, queries, q)) {
            // Fall through to the search below; this call only checks that a solution exists at all.
        } else {
            return -1;
        }
        // More queries never hurt, so the valid counts start at some point and run to the end.
        int lo = 0, hi = q;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            if (zeroedAfter(nums, queries, mid)) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return lo;
    }

    // True when the first k queries can bring every element down to zero.
    private static boolean zeroedAfter(int[] nums, int[][] queries, int k) {
        int n = nums.length;
        long[] diff = new long[n + 1];
        for (int idx = 0; idx < k; idx++) {
            int l = queries[idx][0], r = queries[idx][1], val = queries[idx][2];
            diff[l] += val;
            diff[r + 1] -= val;
        }
        long total = 0;
        for (int i = 0; i < n; i++) {
            total += diff[i];
            if (total < nums[i]) return false;
        }
        return true;
    }
}
