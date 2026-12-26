/**
 * @param {string} s
 * @return {number}
 */
function maxPower(s) {
    let best = 0;
    for (let start = 0; start < s.length; start++) {
        let end = start;
        while (end < s.length && s[end] === s[start]) {
            end++;
        }
        const length = end - start;
        best = Math.max(best, length);
    }
    return best;
}
