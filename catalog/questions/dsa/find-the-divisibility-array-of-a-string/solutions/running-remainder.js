/**
 * @param {string} word
 * @param {number} m
 * @return {number[]}
 */
function divisibilityArray(word, m) {
    const result = [];
    let remainder = 0;
    for (const ch of word) {
        const digit = ch.charCodeAt(0) - 48;
        const tens = remainder * 10;
        const total = tens + digit;
        remainder = total % m;
        result.push(remainder === 0 ? 1 : 0);
    }
    return result;
}
