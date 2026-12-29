function maximizeWin(prizePositions, k) {
    const xs = prizePositions;  // sorted
    const n = xs.length;
    // cnt[i]: prizes a window starting at xs[i] covers, counting from index i onward.
    const cnt = new Array(n).fill(0);
    let r = 0;  // the first prize past the window
    for (let i = 0; i < n; i++) {
        const start = xs[i];
        const end = start + k;
        r = Math.max(r, i);
        while (r < n && xs[r] <= end) r++;
        cnt[i] = r - i;
    }
    // best[j]: the most prizes one window covers when it starts at index 0 through j.
    const best = new Array(n).fill(0);
    let top = 0;
    for (let j = 0; j < n; j++) {
        top = Math.max(top, cnt[j]);
        best[j] = top;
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
    for (let later = 0; later < n; later++) {
        // The earlier window ends before xs[later] only if it starts before this limit.
        const limit = xs[later] - k;
        const t = firstAtLeast(limit) - 1;  // the last prize it may start at
        const before = t >= 0 ? best[t] : 0;
        const total = cnt[later] + before;
        ans = Math.max(ans, total);
    }
    return ans;
}
