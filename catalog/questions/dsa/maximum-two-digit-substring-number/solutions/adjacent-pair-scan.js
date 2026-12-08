/**
 * @param {string} s
 * @return {number}
 */
function maxTwoDigit(s) {
    let best = 0;
    for (let i = 0; i + 1 < s.length; i++) {
        best = Math.max(best, (s.charCodeAt(i) - 48) * 10 + (s.charCodeAt(i + 1) - 48));
    }
    return best;
}
