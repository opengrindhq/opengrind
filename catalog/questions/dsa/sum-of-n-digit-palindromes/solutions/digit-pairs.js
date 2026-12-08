/**
 * @param {number} n
 * @return {string}
 */
function sumPalindromes(n) {
    const half = Math.floor((n + 1) / 2);
    const lowest = n === 1 ? 0 : 1;
    const combos = BigInt(10 - lowest) * 10n ** BigInt(half - 1);
    let total = 0n;
    for (let i = 0; i < half; i++) {
        const perDigit = i === 0 ? combos / BigInt(10 - lowest) : combos / 10n;
        const j = n - 1 - i;
        const weight = i === j ? 10n ** BigInt(j) : 10n ** BigInt(j) + 10n ** BigInt(i);
        total += 45n * perDigit * weight;
    }
    return total.toString();
}
