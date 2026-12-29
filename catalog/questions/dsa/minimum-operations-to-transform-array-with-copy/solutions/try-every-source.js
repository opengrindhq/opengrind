function minOperations(a, b) {
    a = [...a].sort((x, y) => x - y);
    b = [...b].sort((x, y) => x - y);
    const n = a.length;
    let best = Infinity;
    for (let k = 0; k < n; k++) {
        // Write a[k] twice, then line a up with b, place by place.
        const lineup = [...a.slice(0, k + 1), ...a.slice(k)];
        let before = 0, after = 0;
        for (let t = 0; t < k; t++) before += Math.abs(lineup[t] - b[t]);
        for (let t = k + 2; t <= n; t++) after += Math.abs(lineup[t] - b[t]);
        // The copied entry and its copy share their walk, so they cost one stretch.
        const source = a[k], small = b[k], large = b[k + 1];
        const spread = Math.max(source, large) - Math.min(source, small);
        const total = before + spread + after;
        best = Math.min(best, total);
    }
    return best + 1;
}
