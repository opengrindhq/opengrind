/**
 * @param {string} s
 * @return {boolean}
 */
function isSubstringPresent(s) {
    const backward = s.split('').reverse().join('');
    const pieces = new Set();
    for (let i = 0; i + 1 < s.length; i++) {
        const piece = s.slice(i, i + 2);
        pieces.add(piece);
    }
    for (let j = 0; j + 1 < backward.length; j++) {
        const other = backward.slice(j, j + 2);
        if (pieces.has(other)) return true;
    }
    return false;
}
