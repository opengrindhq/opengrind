function leastScore(values) {
    const n = values.length;
    let best = Infinity;
    for (let first = 0; first < n - 1; first++) {
        for (let second = first + 1; second < n; second++) {
            let lowest = Infinity;
            let highest = -Infinity;
            for (let k = 0; k < n; k++) {
                if (k === first || k === second) continue;
                lowest = Math.min(lowest, values[k]);
                highest = Math.max(highest, values[k]);
            }
            const spread = highest - lowest;
            best = Math.min(best, spread);
        }
    }
    // The changed values copy a kept one, so the low score is 0 and the spread is the whole score.
    return best;
}
