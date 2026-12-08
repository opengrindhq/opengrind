/**
 * @param {string} s
 * @param {number} k
 * @return {boolean}
 */
function hasAllCodes(s, k) {
    const total = 1 << k;
    if (s.length - k + 1 < total) return false;
    const mask = total - 1;
    const seen = new Uint8Array(total);
    let found = 0, code = 0;
    for (let i = 0; i < s.length; i++) {
        code = ((code << 1) | (s[i] === '1' ? 1 : 0)) & mask;
        if (i >= k - 1 && !seen[code]) {
            seen[code] = 1;
            if (++found === total) return true;
        }
    }
    return false;
}
