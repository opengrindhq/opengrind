function numPairsDivisibleBy60(time) {
    const counts = new Array(60).fill(0);
    let total = 0;
    for (const t of time) {
        const r = t % 60;
        total += counts[(60 - r) % 60];
        counts[r]++;
    }
    return total;
}
