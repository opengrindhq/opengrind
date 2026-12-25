/**
 * @param {number} n
 * @param {number} k
 * @return {number}
 */
function kthFactor(n, k) {
    const small = [];
    const partners = [];
    for (let d = 1; d * d <= n; d++) {
        const other = Math.floor(n / d);
        const remainder = n % d;
        if (remainder === 0) {
            small.push(d);
            if (other !== d) {
                partners.push(other);
            }
        }
    }
    const factors = [...small];
    for (let i = partners.length - 1; i >= 0; i--) {
        factors.push(partners[i]);
    }
    return k <= factors.length ? factors[k - 1] : -1;
}
