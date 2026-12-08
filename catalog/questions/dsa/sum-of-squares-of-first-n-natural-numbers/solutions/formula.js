/**
 * @param {number} n
 * @return {number}
 */
function sumOfSquares(n) {
    // BigInt keeps the product exact; Number() rounds only the final answer.
    const m = BigInt(n);
    return Number(m * (m + 1n) * (2n * m + 1n) / 6n);
}
