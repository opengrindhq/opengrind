/**
 * @param {string} s
 * @return {number}
 */
function countBinarySubstrings(s) {
    let prev = 0;  // length of the block before the current one
    let cur = 0;   // length of the current block
    let total = 0;
    for (let i = 0; i < s.length; i++) {
        cur++;
        if (i + 1 === s.length || s[i + 1] !== s[i]) {
            const shorter = Math.min(prev, cur);
            total += shorter;
            prev = cur;
            cur = 0;
        }
    }
    return total;
}
