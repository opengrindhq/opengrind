/**
 * @param {string} s
 * @return {number}
 */
function secondsToRemoveOccurrences(s) {
    let seconds = 0, zeros = 0;
    for (const ch of s) {
        if (ch === '0') {
            zeros++;
        } else if (zeros > 0) {
            seconds = Math.max(seconds + 1, zeros);
        }
    }
    return seconds;
}
