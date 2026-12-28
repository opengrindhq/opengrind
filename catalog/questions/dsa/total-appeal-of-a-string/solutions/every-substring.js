/**
 * @param {string} s
 * @return {number}
 */
function appealSum(s) {
    let total = 0;
    for (let start = 0; start < s.length; start++) {
        const seen = new Set();
        for (let end = start; end < s.length; end++) {
            seen.add(s[end]);
            const appeal = seen.size;
            total += appeal;
        }
    }
    return total;
}
