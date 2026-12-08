/**
 * @param {number[]} timestamps
 * @param {number} window
 * @return {number}
 */
function maxRequests(timestamps, window) {
    const times = [...timestamps].sort((a, b) => a - b);
    let left = 0, best = 0;
    for (let right = 0; right < times.length; right++) {
        while (times[right] - times[left] > window) left++;
        best = Math.max(best, right - left + 1);
    }
    return best;
}
