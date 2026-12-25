/**
 * @param {number} m
 * @param {number} n
 * @param {number} k
 * @return {number}
 */
function findKthNumber(m, n, k) {
    let value = 1;
    while (true) {
        let atMost = 0;
        for (let i = 1; i <= m; i++) {
            atMost += Math.min(n, Math.floor(value / i));
        }
        if (atMost >= k) {
            return value;
        }
        value++;
    }
}
