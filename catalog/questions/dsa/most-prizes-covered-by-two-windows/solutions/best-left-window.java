class Solution {
    public int maximizeWin(int[] prizePositions, int k) {
        int[] xs = prizePositions;  // sorted
        int n = xs.length;
        // cnt[i]: prizes a window starting at xs[i] covers, counting from index i onward.
        int[] cnt = new int[n];
        int r = 0;  // the first prize past the window
        for (int i = 0; i < n; i++) {
            int start = xs[i];
            int end = start + k;  // at most 2 * 10^9, which fits in an int
            r = Math.max(r, i);
            while (r < n && xs[r] <= end) r++;
            cnt[i] = r - i;
        }
        // best[j]: the most prizes one window covers when it starts at index 0 through j.
        int[] best = new int[n];
        int top = 0;
        for (int j = 0; j < n; j++) {
            top = Math.max(top, cnt[j]);
            best[j] = top;
        }
        int ans = 0;
        for (int later = 0; later < n; later++) {
            // The earlier window ends before xs[later] only if it starts before this limit.
            int limit = xs[later] - k;
            int t = firstAtLeast(xs, limit) - 1;  // the last prize it may start at
            int before = t >= 0 ? best[t] : 0;
            int total = cnt[later] + before;
            ans = Math.max(ans, total);
        }
        return ans;
    }

    // First index whose position is at least the limit.
    private int firstAtLeast(int[] xs, int limit) {
        int lo = 0, hi = xs.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (xs[mid] < limit) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
