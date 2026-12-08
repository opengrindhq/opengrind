/**
 * @param {string} s
 * @return {boolean}
 */
function isSubstringPresent(s) {
    const pairs = new Set();
    for (let i = 0; i + 1 < s.length; i++) pairs.add(s.slice(i, i + 2));
    const reversed = s.split('').reverse().join('');
    for (let i = 0; i + 1 < reversed.length; i++) {
        if (pairs.has(reversed.slice(i, i + 2))) return true;
    }
    return false;
}
