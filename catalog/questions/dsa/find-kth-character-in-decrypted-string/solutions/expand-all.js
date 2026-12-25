/**
 * @param {string} s
 * @param {number} k
 * @return {string}
 */
function kthCharacter(s, k) {
    const parts = [];
    let i = 0;
    const n = s.length;
    while (i < n) {
        let j = i;
        while (j < n && /[a-z]/.test(s[j])) j++;
        let e = j;
        while (e < n && /[0-9]/.test(s[e])) e++;
        parts.push(s.slice(i, j).repeat(Number(s.slice(j, e))));
        i = e;
    }
    const text = parts.join('');
    return text[k - 1];
}
