/**
 * @param {string} s
 * @return {number}
 */
function maxPower(s) {
    let best = 1, run = 1;
    for (let i = 1; i < s.length; i++) {
        run = s[i] === s[i - 1] ? run + 1 : 1;
        best = Math.max(best, run);
    }
    return best;
}
