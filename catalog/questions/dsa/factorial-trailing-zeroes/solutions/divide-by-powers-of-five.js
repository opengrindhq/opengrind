/**
 * @param {number} n
 * @return {number}
 */
function trailingZeroes(n) {
    let total = 0;
    for (let power = 5; power <= n; power *= 5) {
        total += Math.floor(n / power);
    }
    return total;
}
