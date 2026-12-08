/**
 * @param {number[]} xs
 * @param {number[]} ys
 * @param {number} perimeter
 * @return {number}
 */
function maxPoints(xs, ys, perimeter) {
    const half = Math.floor(perimeter / 2);
    const n = xs.length;
    const order = [...Array(n).keys()].sort((a, b) => ys[a] - ys[b]);
    const columns = [...new Set(xs)].sort((a, b) => a - b);
    let best = 0;
    for (let i = 0; i < columns.length; i++) {
        for (let j = i; j < columns.length; j++) {
            const room = half - (columns[j] - columns[i]);
            if (room < 0) break;
            const band = [];
            for (const k of order) {
                if (xs[k] >= columns[i] && xs[k] <= columns[j]) band.push(ys[k]);
            }
            let low = 0;
            for (let high = 0; high < band.length; high++) {
                while (band[high] - band[low] > room) low++;
                best = Math.max(best, high - low + 1);
            }
        }
    }
    return best;
}
