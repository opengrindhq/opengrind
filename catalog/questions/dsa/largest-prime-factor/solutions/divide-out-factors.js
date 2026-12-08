/**
 * @param {number} n
 * @return {number}
 */
function largestPrimeFactor(n) {
    let largest = -1;
    for (let d = 2; d * d <= n; d++) {
        while (n % d === 0) {
            largest = d;
            n /= d;
        }
    }
    if (n > 1) largest = n;
    return largest;
}
