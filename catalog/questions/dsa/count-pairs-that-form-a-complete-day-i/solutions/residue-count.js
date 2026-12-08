function countCompleteDayPairs(hours) {
    const seen = new Array(24).fill(0);
    let pairs = 0;
    for (const h of hours) {
        const leftover = h % 24;
        pairs += seen[(24 - leftover) % 24];
        seen[leftover]++;
    }
    return pairs;
}
