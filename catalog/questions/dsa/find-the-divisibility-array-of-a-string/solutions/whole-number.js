/**
 * @param {string} word
 * @param {number} m
 * @return {number[]}
 */
function divisibilityArray(word, m) {
    const result = [];
    const divisor = BigInt(m);
    let value = 0n;
    for (const ch of word) {
        const digit = ch.charCodeAt(0) - 48;
        value = value * 10n + BigInt(digit);
        const remainder = value % divisor;
        result.push(remainder === 0n ? 1 : 0);
    }
    return result;
}
