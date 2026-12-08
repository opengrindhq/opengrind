/**
 * @param {string} s
 * @param {number} k
 * @return {string}
 */
function getEncryptedString(s, k) {
    const n = s.length;
    let result = "";
    for (let i = 0; i < n; i++) {
        result += s[(i + k) % n];
    }
    return result;
}
