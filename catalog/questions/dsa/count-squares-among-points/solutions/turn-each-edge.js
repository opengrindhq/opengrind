/**
 * @param {number[]} xs
 * @param {number[]} ys
 * @return {number}
 */
function countSquares(xs, ys) {
    const key = (x, y) => (x + 5000) * 10000 + (y + 5000);
    const pts = new Set();
    for (let i = 0; i < xs.length; i++) pts.add(key(xs[i], ys[i]));
    let count = 0;
    for (let i = 0; i < xs.length; i++) {
        for (let j = 0; j < xs.length; j++) {
            if (i === j) continue;
            const dx = xs[j] - xs[i], dy = ys[j] - ys[i];
            if (pts.has(key(xs[i] - dy, ys[i] + dx)) && pts.has(key(xs[j] - dy, ys[j] + dx))) count++;
        }
    }
    return count / 4;
}
