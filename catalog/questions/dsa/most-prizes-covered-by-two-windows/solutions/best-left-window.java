class Solution {
    public int maximizeWin(int[] prizePositions, int k) {
        int n = prizePositions.length;  // sorted
        // cnt[i]: prizes a window starting at prizePositions[i] covers, counting from index i onward.
        int[] cnt = new int[n];
        int r = 0;
        for (int i = 0; i < n; i++) {
            r = Math.max(r, i);
            while (r < n && (long) prizePositions[r] <= (long) prizePositions[i] + k) r++;
            cnt[i] = r - i;
        }
        // best[t]: the most prizes one window covers when it starts at index 0 through t.
        int[] best = new int[n];
        int run = 0;
        for (int i = 0; i < n; i++) {
            run = Math.max(run, cnt[i]);
            best[i] = run;
        }
        int ans = 0;
        for (int i = 0; i < n; i++) {
            // Windows starting before prizePositions[i] - k end before prizePositions[i] starts.
            long limit = (long) prizePositions[i] - k;
            int lo = 0, hi = n;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                if (prizePositions[mid] < limit) lo = mid + 1;
                else hi = mid;
            }
            int t = lo - 1;
            int before = t >= 0 ? best[t] : 0;
            ans = Math.max(ans, cnt[i] + before);
        }
        return ans;
    }
}
