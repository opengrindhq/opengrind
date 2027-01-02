function maxDiversity(values, k) {
    const n = values.length;
    // distinct[start][i] is the number of different values in values[start..i-1].
    const distinct = Array.from({length: n + 1}, () => new Array(n + 1).fill(0));
    for (let start = 0; start < n; start++) {
        const seen = new Set();
        for (let i = start + 1; i <= n; i++) {
            const value = values[i - 1];
            seen.add(value);
            const score = seen.size;
            distinct[start][i] = score;
        }
    }
    // best[i] is the best total for the first i values, or -1 if they can't be split into the parts so far.
    let best = new Array(n + 1).fill(-1);
    best[0] = 0;
    for (let part = 1; part <= k; part++) {
        const fewer = best; // the same totals with one part fewer
        best = new Array(n + 1).fill(-1);
        for (let i = 1; i <= n; i++) {
            // The newest part is values[start..i-1].
            for (let start = 0; start < i; start++) {
                if (fewer[start] >= 0) {
                    const total = fewer[start] + distinct[start][i];
                    best[i] = Math.max(best[i], total);
                }
            }
        }
    }
    return best[n];
}
