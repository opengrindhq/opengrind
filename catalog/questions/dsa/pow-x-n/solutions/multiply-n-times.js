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
    for (let used = 0; used < exp; used++) {
        result *= x;
    }
    return result;
}
