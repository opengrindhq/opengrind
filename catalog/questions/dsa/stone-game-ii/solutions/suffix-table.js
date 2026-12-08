/**
 * @param {number[]} piles
 * @return {number}
 */
function stoneGameIi(piles) {
    const n = piles.length;
    const rest = new Array(n + 1).fill(0);
    for (let i = n - 1; i >= 0; i--) rest[i] = rest[i + 1] + piles[i];
    const best = Array.from({ length: n + 1 }, () => new Array(n + 2).fill(0));
    for (let i = n - 1; i >= 0; i--) {
        for (let m = 1; m <= n; m++) {
            let top = 0;
            for (let x = 1; x <= Math.min(2 * m, n - i); x++) {
                top = Math.max(top, rest[i] - best[i + x][Math.max(m, x)]);
            }
            best[i][m] = top;
        }
    }
    return best[0][1];
}
