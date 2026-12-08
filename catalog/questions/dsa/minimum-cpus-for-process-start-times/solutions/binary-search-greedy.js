function minCpus(starts, duration) {
    const order = [...starts].sort((a, b) => a - b);
    const n = order.length;
    const target = order[n - 1] + duration;
    const fits = (k) => {
        const finish = [];
        for (let i = 0; i < n; i++) {
            const free = i >= k ? finish[i - k] : 0;
            finish.push(Math.max(order[i], free) + duration);
        }
        return finish[n - 1] <= target;
    };
    let lo = 1, hi = n;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (fits(mid)) hi = mid;
        else lo = mid + 1;
    }
    return lo;
}
