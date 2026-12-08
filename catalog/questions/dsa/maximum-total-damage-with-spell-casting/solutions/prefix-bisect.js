function maximumTotalDamage(power) {
    const weight = new Map();
    for (const p of power) weight.set(p, (weight.get(p) || 0) + p);
    const values = [...weight.keys()].sort((a, b) => a - b);
    const d = values.length;
    // best[i]: best total using only the first i distinct damages.
    const best = new Array(d + 1).fill(0);
    for (let idx = 0; idx < d; idx++) {
        const v = values[idx];
        // Binary search for how many earlier damages are at most v - 3.
        let lo = 0, hi = idx;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (values[mid] <= v - 3) lo = mid + 1;
            else hi = mid;
        }
        best[idx + 1] = Math.max(best[idx], best[lo] + weight.get(v));
    }
    return best[d];
}
