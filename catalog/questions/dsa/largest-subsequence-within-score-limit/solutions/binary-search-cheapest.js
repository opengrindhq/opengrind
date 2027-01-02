function longestWithinLimit(values, limit) {
    const n = values.length;
    let lo = 0, hi = n;
    while (lo < hi) {
        const mid = Math.floor((lo + hi + 1) / 2);
        // What each position costs when mid of them are chosen.
        const costs = values.map((value, i) => mid * (i + 1) + value);
        const cheapest = [...costs].sort((a, b) => a - b).slice(0, mid);
        let total = 0;
        for (const cost of cheapest) {
            total += cost;
        }
        if (total <= limit) {
            lo = mid;
        } else {
            hi = mid - 1;
        }
    }
    return lo;
}
