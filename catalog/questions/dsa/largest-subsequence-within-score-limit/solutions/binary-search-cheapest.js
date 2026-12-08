function longestWithinLimit(values, limit) {
    const n = values.length;
    const minScore = (k) => {
        const costs = values.map((v, i) => k * (i + 1) + v);
        costs.sort((a, b) => a - b);
        let total = 0;
        for (let i = 0; i < k; i++) total += costs[i];
        return total;
    };
    let lo = 0, hi = n;
    while (lo < hi) {
        const mid = Math.floor((lo + hi + 1) / 2);
        if (minScore(mid) <= limit) lo = mid;
        else hi = mid - 1;
    }
    return lo;
}
