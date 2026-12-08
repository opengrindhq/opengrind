/**
 * @param {number} n
 * @param {number} k
 * @return {number}
 */
function kthFactor(n, k) {
    const small = [];
    const partners = [];
    for (let d = 1; d * d <= n; d++) {
        if (n % d === 0) {
            small.push(d);
            if (d !== n / d) {
                partners.push(n / d);
            }
        }
    }
    const factors = small.concat(partners.reverse());
    return k <= factors.length ? factors[k - 1] : -1;
}
