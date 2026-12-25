/**
 * @param {string} s
 * @param {number} k
 * @return {boolean}
 */
function hasAllCodes(s, k) {
    const total = 1 << k;
    const last = s.length - k;
    const windows = new Set();
    for (let i = 0; i <= last; i++) {
        const window = s.slice(i, i + k);
        windows.add(window);
    }
    return windows.size === total;
}
