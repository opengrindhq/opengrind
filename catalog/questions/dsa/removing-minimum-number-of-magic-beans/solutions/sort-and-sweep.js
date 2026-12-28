function minimumRemoval(beans) {
    const sizes = [...beans].sort((a, b) => a - b);
    const n = sizes.length;
    const total = sizes.reduce((sum, b) => sum + b, 0);
    let best = total;
    for (let i = 0; i < n; i++) {
        const size = sizes[i];
        // Bags before index i are emptied; bags from index i onward are trimmed down to size.
        const count = n - i;
        const kept = count * size;
        const cost = total - kept;
        best = Math.min(best, cost);
    }
    return best;
}
