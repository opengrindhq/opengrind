/**
 * @param {number[]} timestamps
 * @param {number} window
 * @return {number}
 */
function maxRequests(timestamps, window) {
    const times = [...timestamps].sort((a, b) => a - b);
    let left = 0, best = 0;
    for (let right = 0; right < times.length; right++) {
        let span = times[right] - times[left];
        while (span > window) {  // too far for times[left], and later times are farther still
            left++;
            span = times[right] - times[left];
        }
        const count = right - left + 1;
        best = Math.max(best, count);
    }
    return best;
}
