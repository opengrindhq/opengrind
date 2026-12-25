/**
 * @param {number[]} timeSeries
 * @param {number} duration
 * @return {number}
 */
function findPoisonedDuration(timeSeries, duration) {
    // No later strike resets the last one, so it always counts in full.
    let total = duration;
    for (let i = 0; i + 1 < timeSeries.length; i++) {
        const strike = timeSeries[i], nextStrike = timeSeries[i + 1];
        const gap = nextStrike - strike;
        // The poison ends when it runs out or when the next strike resets it, whichever comes first.
        const added = Math.min(duration, gap);
        total += added;
    }
    return total;
}
