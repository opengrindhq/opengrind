function minSumAfterRemoval(values, m) {
    let total = 0;
    for (const v of values) total += v;
    let window = 0;
    for (let i = 0; i < m; i++) window += values[i];
    let best = window;
    for (let i = m; i < values.length; i++) {
        window += values[i] - values[i - m];
        best = Math.max(best, window);
    }
    return total - best;
}
