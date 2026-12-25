/**
 * @param {string} integerPart
 * @param {string} fractionalPart
 * @return {number[]}
 */
function convertDecimal(integerPart, fractionalPart) {
    const top = BigInt(integerPart) * 100000000n + BigInt(fractionalPart);
    const bottom = 100000000n;
    let factor = top;
    let other = bottom;
    while (other !== 0n) {
        const leftover = factor % other;
        factor = other;
        other = leftover;
    }
    return [Number(top / factor), Number(bottom / factor)];
}
