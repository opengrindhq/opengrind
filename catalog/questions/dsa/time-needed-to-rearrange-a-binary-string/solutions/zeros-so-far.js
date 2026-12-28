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
            const behind = seconds + 1;  // one second after the 1 ahead, at the earliest
            seconds = Math.max(behind, zeros);
        }
    }
    return seconds;
}
