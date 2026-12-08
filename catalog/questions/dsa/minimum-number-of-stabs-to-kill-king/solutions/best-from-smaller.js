function minStabs(n) {
    const best = new Array(n + 1).fill(0);
    for (let h = 1; h <= n; h++) {
        best[h] = 1 + best[h - 1];
        for (let d = 2; d * d <= h; d++) {
            if (h % d === 0) best[h] = Math.min(best[h], 1 + best[h / d]);
        }
    }
    return best[n];
}
