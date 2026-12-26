function maximumTotalDamage(power) {
    const groupTotal = new Map();
    for (const p of power) groupTotal.set(p, (groupTotal.get(p) || 0) + p);
    const values = [...groupTotal.keys()].sort((a, b) => a - b);
    const d = values.length;
    const best = new Array(d + 1).fill(0); // best[i]: best total using only the first i different damages
    for (let i = 1; i <= d; i++) {
        const v = values[i - 1];
        const limit = v - 3; // an earlier damage up to here fits with v
        // Binary search: j ends as how many earlier damages fit.
        let j = 0, hi = i - 1;
        while (j < hi) {
            const mid = (j + hi) >> 1;
            if (values[mid] <= limit) j = mid + 1;
            else hi = mid;
        }
        const group = groupTotal.get(v);
        const cast = best[j] + group;
        const skip = best[i - 1];
        best[i] = Math.max(skip, cast);
    }
    return best[d];
}
