function leastScore(values) {
    const ordered = [...values].sort((a, b) => a - b);
    const n = ordered.length;
    let best = ordered[n - 1] - ordered[0];
    // Two values are changed: `start` of them are the smallest, the rest are the largest.
    for (let start = 0; start < 3; start++) {
        const end = start + n - 3;
        const spread = ordered[end] - ordered[start];
        best = Math.min(best, spread);
    }
    // A changed value can copy a kept one, so the low score is 0 and the spread is the whole score.
    return best;
}
