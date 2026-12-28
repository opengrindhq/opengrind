/**
 * @param {number} m
 * @param {number} n
 * @param {number[][]} prices
 * @return {number}
 */
function sellingWood(m, n, prices) {
    // best[h][w]: the most money from a piece h tall and w wide. It starts as the price of selling it whole.
    const best = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
    for (const [tall, wide, amount] of prices) best[tall][wide] = amount;
    for (let h = 1; h <= m; h++) {
        for (let w = 1; w <= n; w++) {
            const whole = best[h][w];
            let value = whole;
            // Cut across, after i units of height. Both pieces are shorter, so their values are ready.
            for (let i = 1; i <= Math.floor(h / 2); i++) {
                const top = best[i][w], bottom = best[h - i][w];
                const across = top + bottom;
                value = Math.max(value, across);
            }
            // Cut down, after j units of width. Both pieces are narrower.
            for (let j = 1; j <= Math.floor(w / 2); j++) {
                const left = best[h][j], right = best[h][w - j];
                const down = left + right;
                value = Math.max(value, down);
            }
            best[h][w] = value;
        }
    }
    return best[m][n];
}
