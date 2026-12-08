/**
 * @param {number} n
 * @return {number}
 */
function minSteps(n) {
    let total = 0;
    for (let d = 2; d * d <= n; d++) {
        while (n % d === 0) {
            total += d;
            n /= d;
        }
    }
    if (n > 1) total += n;
    return total;
}
