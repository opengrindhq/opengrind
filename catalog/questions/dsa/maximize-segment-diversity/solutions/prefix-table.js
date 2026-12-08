function maxDiversity(values, k) {
    const n = values.length;
    const distinct = Array.from({length: n + 1}, () => new Array(n + 1).fill(0));
    for (let j = 0; j < n; j++) {
        const seen = new Set();
        for (let i = j; i < n; i++) {
            seen.add(values[i]);
            distinct[j][i + 1] = seen.size;
        }
    }
    let best = new Array(n + 1).fill(-1);
    best[0] = 0;
    for (let step = 0; step < k; step++) {
        const nxt = new Array(n + 1).fill(-1);
        for (let i = 1; i <= n; i++) {
            for (let j = 0; j < i; j++) {
                if (best[j] >= 0) {
                    nxt[i] = Math.max(nxt[i], best[j] + distinct[j][i]);
                }
            }
        }
        best = nxt;
    }
    return best[n];
}
