/**
 * @param {number} n
 * @return {number}
 */
function getMoneyAmount(n) {
    // best[lo][hi] is the least money needed when the number is somewhere from lo to hi.
    const best = Array.from({ length: n + 2 }, () => new Array(n + 2).fill(0));
    for (let length = 2; length <= n; length++) {
        for (let lo = 1; lo + length - 1 <= n; lo++) {
            const hi = lo + length - 1;
            let cheapest = Infinity;
            for (let x = lo; x <= hi; x++) {
                const worst = x + Math.max(best[lo][x - 1], best[x + 1][hi]);
                cheapest = Math.min(cheapest, worst);
            }
            best[lo][hi] = cheapest;
        }
    }
    return best[1][n];
}
