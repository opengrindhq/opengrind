/**
 * @param {number[]} timestamps
 * @param {number} window
 * @return {number}
 */
function maxRequests(timestamps, window) {
    let best = 0;
    for (const start of timestamps) {
        const end = start + window;  // the last time this window still covers
        let count = 0;
        for (const t of timestamps) {
            if (start <= t && t <= end) count++;
        }
        best = Math.max(best, count);
    }
    return best;
}
