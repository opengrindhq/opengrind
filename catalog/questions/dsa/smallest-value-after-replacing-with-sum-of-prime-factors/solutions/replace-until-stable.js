/**
 * @param {number} n
 * @return {number}
 */
function smallestValue(n) {
    while (true) {
        let total = 0, m = n;
        for (let d = 2; d * d <= m; d++) {
            while (m % d === 0) {
                total += d;
                m /= d;
            }
        }
        if (m > 1) total += m;
        if (total === n) return n;
        n = total;
    }
}
