function findBestValue(arr, target) {
    const largest = Math.max(...arr);
    let bestValue = 0, bestGap = null;
    for (let value = 0; value <= largest; value++) {
        let total = 0;
        for (const a of arr) total += Math.min(a, value);
        const gap = Math.abs(total - target);
        if (bestGap === null || gap < bestGap) {
            bestValue = value;
            bestGap = gap;
        }
    }
    return bestValue;
}
