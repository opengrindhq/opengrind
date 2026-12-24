/**
 * @param {number} n
 * @return {boolean}
 */
function isPowerOfFour(n) {
    if (n <= 0) {
        return false; // four divides zero forever
    }
    while (n % 4 === 0) {
        n /= 4;
    }
    return n === 1;
}
