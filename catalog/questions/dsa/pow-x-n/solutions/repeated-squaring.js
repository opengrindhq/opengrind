/**
 * @param {number} x
 * @param {number} n
 * @return {number}
 */
function myPow(x, n) {
    let exp = n;
    if (exp < 0) {
        x = 1 / x;
        exp = -exp;
    }
    let result = 1;
    while (exp > 0) {
        if (exp % 2 === 1) {
            result *= x;
        }
        x *= x;
        exp = Math.floor(exp / 2);
    }
    return result;
}
