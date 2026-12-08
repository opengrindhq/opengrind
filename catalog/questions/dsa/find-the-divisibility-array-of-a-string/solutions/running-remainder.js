/**
 * @param {string} word
 * @param {number} m
 * @return {number[]}
 */
function divisibilityArray(word, m) {
    const result = [];
    let remainder = 0;
    for (const ch of word) {
        remainder = (remainder * 10 + (ch.charCodeAt(0) - 48)) % m;
        result.push(remainder === 0 ? 1 : 0);
    }
    return result;
}
