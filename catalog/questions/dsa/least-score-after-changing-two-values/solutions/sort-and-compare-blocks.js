function leastScore(values) {
    const ordered = [...values].sort((a, b) => a - b);
    const n = ordered.length;
    return Math.min(ordered[n - 3] - ordered[0], ordered[n - 2] - ordered[1], ordered[n - 1] - ordered[2]);
}
