function putMarbles(weights, k) {
    const n = weights.length;
    let highest = -Infinity, lowest = Infinity;
    // Every way to choose k - 1 cuts. A cut at i falls between marble i and marble i + 1.
    const cuts = Array.from({ length: k - 1 }, (_, j) => j);
    while (true) {
        // The first marble starts a piece and the last one ends a piece.
        let first_sum = weights[0], last_sum = weights[n - 1];
        for (const cut of cuts) {
            last_sum += weights[cut];
            first_sum += weights[cut + 1];
        }
        const score = first_sum + last_sum;
        highest = Math.max(highest, score);
        lowest = Math.min(lowest, score);
        // The next choice: raise the last cut that still can move, and restart the ones after it.
        let j = k - 2;
        while (j >= 0 && cuts[j] === n - k + j) j--;
        if (j < 0) return highest - lowest;
        cuts[j]++;
        for (let m = j + 1; m < k - 1; m++) cuts[m] = cuts[m - 1] + 1;
    }
}
