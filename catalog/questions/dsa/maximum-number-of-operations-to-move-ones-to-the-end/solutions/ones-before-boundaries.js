/**
 * @param {string} s
 * @return {number}
 */
function maxOperations(s) {
    let onesSoFar = 0;
    let total = 0;
    for (let i = 0; i < s.length; i++) {
        if (s[i] === '1') {
            onesSoFar++;
        } else if (i > 0 && s[i - 1] === '1') {
            total += onesSoFar;
        }
    }
    return total;
}
