function maxPower(stations, r, k) {
    const n = stations.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + stations[i];
    const power = [];
    for (let i = 0; i < n; i++) power.push(prefix[Math.min(n, i + r + 1)] - prefix[Math.max(0, i - r)]);

    // Can k stations lift every city to target? Missing stations go as far right as they reach.
    const enough = (target) => {
        const added = new Array(n + 1).fill(0);
        let extra = 0, used = 0;
        for (let i = 0; i < n; i++) {
            extra += added[i];
            const shortBy = target - power[i] - extra;
            if (shortBy > 0) {
                used += shortBy;
                if (used > k) return false;
                extra += shortBy;
                added[Math.min(n, i + 2 * r + 1)] -= shortBy;
            }
        }
        return true;
    };

    let lo = power.reduce((a, b) => Math.min(a, b));
    let hi = lo + k;
    while (lo < hi) {
        const mid = Math.floor((lo + hi + 1) / 2);
        if (enough(mid)) lo = mid;
        else hi = mid - 1;
    }
    return lo;
}
