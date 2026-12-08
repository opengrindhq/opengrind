function maxRevenue(m, billboards, revenue, x) {
    const order = billboards.map((_, i) => i).sort((a, b) => billboards[a] - billboards[b]);
    const pos = order.map(i => billboards[i]);
    const rev = order.map(i => revenue[i]);
    const n = pos.length;
    const dp = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) {
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (pos[mid] <= pos[i] - x) lo = mid + 1;
            else hi = mid;
        }
        dp[i + 1] = Math.max(dp[i], rev[i] + dp[lo]);
    }
    return dp[n];
}
