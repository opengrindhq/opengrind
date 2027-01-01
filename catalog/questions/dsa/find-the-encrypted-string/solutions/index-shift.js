/**
 * @param {string} s
 * @param {number} k
 * @return {string}
 */
function getEncryptedString(s, k) {
    const n = s.length;
    const result = [];
    for (let i = 0; i < n; i++) {
        const target = i + k;
        const spot = target % n;
        const letter = s[spot];
        result.push(letter);
    }
    return result.join("");
}
