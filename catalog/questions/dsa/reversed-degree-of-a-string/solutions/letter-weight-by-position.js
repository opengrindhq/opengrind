/**
 * @param {string} s
 * @return {number}
 */
function reverseDegree(s) {
    let total = 0;
    for (let i = 0; i < s.length; i++) {
        const weight = 27 - (s.charCodeAt(i) - 97 + 1);
        total += weight * (i + 1);
    }
    return total;
}
