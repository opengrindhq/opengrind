function maxScoreSightseeingPair(values) {
    let best = 0; // every neighbouring pair scores at least 1 + 1 - 1 = 1
    const n = values.length;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            const steps = j - i;
            const score = values[i] + values[j] - steps;
            best = Math.max(best, score);
        }
    }
    return best;
}
