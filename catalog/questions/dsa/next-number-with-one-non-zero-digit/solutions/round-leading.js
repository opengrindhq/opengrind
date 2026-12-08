/**
 * @param {number} n
 * @return {number}
 */
function nextOneDigitNumber(n) {
    // BigInt keeps values near 10^18 exact.
    const N = BigInt(n);
    let p = 1n;
    while (p <= N / 10n) p *= 10n;
    return Number((N / p + 1n) * p);
}
