/**
 * @param {number} n
 * @return {number}
 */
function smallestValue(n) {
    while (true) {
        let m = n, total = 0;
        for (let d = 2; d * d <= m; d++) {
            while (m % d === 0) {
                m /= d;
                total += d;
            }
        }
        if (m > 1) total += m;
        if (total === n) return n;
        n = total;
    }
}
