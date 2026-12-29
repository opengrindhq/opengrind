function maxPartitionFactor(xs, ys) {
    const n = xs.length;
    let best = 0;
    // 300 points make more splits than a plain number can count exactly.
    const splits = 1n << BigInt(n - 1);
    // Point 0 stays in group 0: swapping the two groups' names gives the same split.
    // Bit i of the mask says which group point i + 1 is in. Mask 0 would leave group 1 empty.
    for (let mask = 1n; mask < splits; mask++) {
        const group = [0];
        for (let i = 0; i < n - 1; i++) {
            group.push(Number((mask >> BigInt(i)) & 1n));
        }
        // The closest two points that share a group.
        let factor = Infinity;
        for (let a = 0; a < n; a++) {
            for (let b = a + 1; b < n; b++) {
                if (group[a] === group[b]) {
                    factor = Math.min(factor, Math.abs(xs[a] - xs[b]) + Math.abs(ys[a] - ys[b]));
                }
            }
        }
        // With two points there is no such pair, and the factor is 0.
        if (factor === Infinity) factor = 0;
        best = Math.max(best, factor);
    }
    return best;
}
