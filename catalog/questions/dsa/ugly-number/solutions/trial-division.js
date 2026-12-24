/**
 * @param {number} n
 * @return {boolean}
 */
function isUgly(n) {
    if (n <= 0) return false;
    let d = 2;
    while (d * d <= n) {
        while (n % d === 0) {
            if (d !== 2 && d !== 3 && d !== 5) return false;
            n /= d;
        }
        d++;
    }
    // What is left is one, or a prime, which is only allowed when it is 2, 3 or 5.
    return n === 1 || n === 2 || n === 3 || n === 5;
}
