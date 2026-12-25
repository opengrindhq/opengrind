/**
 * @param {string} s
 * @param {number} k
 * @return {string}
 */
function kthCharacter(s, k) {
    let before = 0;  // characters of the decrypted string that come before this piece
    let i = 0;
    const n = s.length;
    while (i < n) {
        let j = i;
        while (j < n && /[a-z]/.test(s[j])) j++;
        const letters = s.slice(i, j);
        let e = j;
        while (e < n && /[0-9]/.test(s[e])) e++;
        const count = Number(s.slice(j, e));
        i = e;
        const size = letters.length * count;
        const last = before + size;  // the piece's last position
        if (k <= last) {
            const inside = k - before - 1;  // the piece's characters before position k
            const place = inside % letters.length;
            return letters[place];
        }
        before = last;
    }
    return '?';
}
