/**
 * @param {number} m
 * @param {number} n
 * @param {number[][]} prices
 * @return {number}
 */
function sellingWood(m, n, prices) {
    const best = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
    for (const [h, w, price] of prices) best[h][w] = price;
    for (let h = 1; h <= m; h++) {
        for (let w = 1; w <= n; w++) {
            let value = best[h][w];
            // Cuts across the height, then across the width, using pieces that are already filled in.
            for (let i = 1; i <= Math.floor(h / 2); i++) value = Math.max(value, best[i][w] + best[h - i][w]);
            for (let j = 1; j <= Math.floor(w / 2); j++) value = Math.max(value, best[h][j] + best[h][w - j]);
            best[h][w] = value;
        }
    }
    return best[m][n];
}
