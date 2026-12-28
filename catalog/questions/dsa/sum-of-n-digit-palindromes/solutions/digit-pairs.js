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
        const digitTotal = 45n * perDigit; // 0 + 1 + ... + 9 = 45
        const j = n - 1 - i;
        const leftPlace = 10n ** BigInt(j), rightPlace = 10n ** BigInt(i);
        const weight = i === j ? leftPlace : leftPlace + rightPlace;
        const added = digitTotal * weight;
        total += added;
    }
    return total.toString();
}
