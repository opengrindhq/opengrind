function maxTotalReward(durations, deadlines) {
    const sorted = [...durations].sort((a, b) => a - b);
    let total = deadlines.reduce((s, d) => s + d, 0);
    let elapsed = 0;
    for (const d of sorted) {
        elapsed += d;
        total -= elapsed;
    }
    return total;
}
