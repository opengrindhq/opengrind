/**
 * @param {number} n
 * @param {number} k
 * @return {number}
 */
function kthFactor(n, k) {
    let count = 0;
    for (let d = 1; d <= n; d++) {
        const remainder = n % d;
        if (remainder === 0) {
            count++;
            if (count === k) {
                return d;
            }
        }
    }
    return -1;
}
