/**
 * @param {number} m
 * @param {number} n
 * @param {number[][]} prices
 * @return {number}
 */
function sellingWood(m, n, prices) {
    const price = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
    for (const [tall, wide, amount] of prices) price[tall][wide] = amount;

    function bestOf(h, w) {
        let value = price[h][w];  // sold whole, or worth nothing if nobody prices this shape
        // Cut across: a top piece i tall and a bottom piece h - i tall.
        for (let i = 1; i < h; i++) {
            const first = bestOf(i, w);
            const second = bestOf(h - i, w);
            const total = first + second;
            value = Math.max(value, total);
        }
        // Cut down: a left piece j wide and a right piece w - j wide.
        for (let j = 1; j < w; j++) {
            const first = bestOf(h, j);
            const second = bestOf(h, w - j);
            const total = first + second;
            value = Math.max(value, total);
        }
        return value;
    }

    return bestOf(m, n);
}
