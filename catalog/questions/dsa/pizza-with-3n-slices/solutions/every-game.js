function maxSizeSlices(slices) {
    const m = slices.length;
    if (m === 0) return 0;
    let best = 0;
    // Try every slice as this round's pick, then play every game on the slices left.
    for (let first = 0; first < m; first++) {
        const size = slices[first];
        // Alice takes slice (first - 1 + m) % m and Bob takes slice (first + 1) % m.
        // What is left, clockwise, starting just after Bob's slice.
        const left = [];
        for (let k = 2; k < m - 1; k++) left.push(slices[(first + k) % m]);
        const rest = maxSizeSlices(left);
        const total = size + rest;
        best = Math.max(best, total);
    }
    return best;
}
