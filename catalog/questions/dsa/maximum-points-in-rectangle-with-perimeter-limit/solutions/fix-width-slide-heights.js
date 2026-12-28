/**
 * @param {number[]} xs
 * @param {number[]} ys
 * @param {number} perimeter
 * @return {number}
 */
function maxPoints(xs, ys, perimeter) {
    const half = Math.floor(perimeter / 2); // width + height may use this much
    const points = xs.map((x, k) => [x, ys[k]]).sort((a, b) => a[1] - b[1]); // lowest point first
    const columns = [...new Set(xs)].sort((a, b) => a - b);
    let best = 0;
    for (let i = 0; i < columns.length; i++) {
        const left = columns[i];
        for (let j = i; j < columns.length; j++) {
            const right = columns[j];
            const width = right - left;
            const room = half - width; // what is left for the height
            if (room < 0) break;       // sides further right are wider still
            const band = [];
            for (const [x, y] of points) {
                if (left <= x && x <= right) band.push(y);
            }
            let low = 0;
            for (let high = 0; high < band.length; high++) {
                while (band[high] - band[low] > room) low++;
                const count = high - low + 1;
                best = Math.max(best, count);
            }
        }
    }
    return best;
}
