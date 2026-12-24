/**
 * @param {number} n
 * @return {number}
 */
function trailingZeroes(n) {
    let total = 0;
    let power = 5;
    while (power <= n) {
        const count = Math.floor(n / power);  // how many numbers up to n are multiples of power
        total += count;
        power *= 5;
    }
    return total;
}
