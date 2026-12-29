function maxPower(stations, r, k) {
    const n = stations.length;
    const power = new Array(n).fill(0);
    for (let i = 0; i < n; i++) {
        for (let j = Math.max(0, i - r); j <= Math.min(n - 1, i + r); j++) power[i] += stations[j];
    }

    // Walk left to right. A short city gets its missing stations as far right as their range
    // reaches, so they also help the cities after it.
    const stationsNeeded = (target) => {
        const now = power.slice();
        const built = new Array(n).fill(0);
        for (let i = 0; i < n; i++) {
            const shortBy = target - now[i];
            if (shortBy > 0) {
                const build = Math.min(n - 1, i + r);
                built[build] += shortBy;
                const first = build - r, last = Math.min(n - 1, build + r);
                for (let j = first; j <= last; j++) now[j] += shortBy;
            }
        }
        const total = built.reduce((a, b) => a + b, 0);
        return total;
    };

    let best = power.reduce((a, b) => Math.min(a, b));
    while (true) {
        const target = best + 1;
        const needed = stationsNeeded(target);
        if (needed > k) return best;  // a higher target never needs fewer stations
        best = target;
    }
}
