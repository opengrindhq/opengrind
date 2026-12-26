/**
 * @param {number} n
 * @return {number}
 */
function sumOfSquares(n) {
    let total = 0;
    for (let i = 1; i <= n; i++) {
        for (let count = 0; count < i; count++) {
            total += i;
        }
    }
    return total;
}
