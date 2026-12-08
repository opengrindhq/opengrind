function minimumRemoval(beans) {
    const sorted = [...beans].sort((a, b) => a - b);
    const n = sorted.length;
    const total = sorted.reduce((sum, b) => sum + b, 0);
    let best = total;
    for (let i = 0; i < n; i++) {
        best = Math.min(best, total - (n - i) * sorted[i]);
    }
    return best;
}
