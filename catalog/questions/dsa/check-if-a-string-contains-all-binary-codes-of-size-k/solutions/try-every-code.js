/**
 * @param {string} s
 * @param {number} k
 * @return {boolean}
 */
function hasAllCodes(s, k) {
    for (let value = 0; value < (1 << k); value++) {
        const code = value.toString(2).padStart(k, '0');
        const at = s.indexOf(code);
        if (at < 0) return false;
    }
    return true;
}
