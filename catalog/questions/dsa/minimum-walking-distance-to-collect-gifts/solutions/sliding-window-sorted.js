function minWalkingDistance(positions, k) {
    const ordered = [...positions].sort((a, b) => a - b);
    let best = Infinity;
    for (let i = k - 1; i < ordered.length; i++) {
        best = Math.min(best, ordered[i] - ordered[i - k + 1]);
    }
    return best;
}
