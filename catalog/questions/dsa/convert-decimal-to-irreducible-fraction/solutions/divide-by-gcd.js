/**
 * @param {string} integerPart
 * @param {string} fractionalPart
 * @return {number[]}
 */
function convertDecimal(integerPart, fractionalPart) {
    const num = BigInt(integerPart) * 100000000n + BigInt(fractionalPart);
    const den = 100000000n;
    let a = num;
    let b = den;
    while (b !== 0n) {
        const t = a % b;
        a = b;
        b = t;
    }
    return [Number(num / a), Number(den / a)];
}
