function maximizeWin(prizePositions, k) {
    const xs = prizePositions;  // sorted
    const n = xs.length;
    // cnt[i]: prizes a window starting at xs[i] covers, counting from index i onward.
    const cnt = new Array(n).fill(0);
    let r = 0;
    for (let i = 0; i < n; i++) {
        r = Math.max(r, i);
        while (r < n && xs[r] <= xs[i] + k) r++;
        cnt[i] = r - i;
    }
    // best[t]: the most prizes one window covers when it starts at index 0 through t.
    const best = new Array(n).fill(0);
    let run = 0;
    for (let i = 0; i < n; i++) {
        run = Math.max(run, cnt[i]);
        best[i] = run;
    }
    // First index whose position is at least the limit.
    const firstAtLeast = (limit) => {
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (xs[mid] < limit) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    };
    let ans = 0;
    for (let i = 0; i < n; i++) {
        // Windows starting before xs[i] - k end before xs[i] starts.
        const t = firstAtLeast(xs[i] - k) - 1;
        const before = t >= 0 ? best[t] : 0;
        ans = Math.max(ans, cnt[i] + before);
    }
    return ans;
}
