/**
 * @param {string} s
 * @return {boolean}
 */
function isSortable(s) {
    const n = s.length;
    for (let p = 0; p <= n; p++) {
        const removed = [];
        for (let i = 0; i < n; i++) {
            if ((i < p && s[i] === '0') || (i >= p && s[i] === '1')) removed.push(i);
        }
        let works = true;
        for (let k = 0; k + 1 < removed.length; k++) {
            if (removed[k + 1] - removed[k] === 1) works = false;
        }
        if (works) return true;
    }
    return false;
}
