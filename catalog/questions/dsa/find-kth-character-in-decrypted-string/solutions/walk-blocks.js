/**
 * @param {string} s
 * @param {number} k
 * @return {string}
 */
function kthCharacter(s, k) {
    let total = 0;
    let i = 0;
    const n = s.length;
    while (i < n) {
        let j = i;
        while (j < n && /[a-z]/.test(s[j])) j++;
        const sub = s.slice(i, j);
        let e = j;
        while (e < n && /[0-9]/.test(s[e])) e++;
        const count = Number(s.slice(j, e));
        i = e;
        const block = sub.length * count;
        if (k <= total + block) return sub[(k - total - 1) % sub.length];
        total += block;
    }
    return '?';
}
