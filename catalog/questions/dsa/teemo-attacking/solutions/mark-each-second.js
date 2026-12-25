/**
 * @param {number[]} timeSeries
 * @param {number} duration
 * @return {number}
 */
function findPoisonedDuration(timeSeries, duration) {
    const poisoned = new Set();
    for (const start of timeSeries) {
        for (let second = start; second < start + duration; second++) {
            poisoned.add(second);
        }
    }
    return poisoned.size;
}
