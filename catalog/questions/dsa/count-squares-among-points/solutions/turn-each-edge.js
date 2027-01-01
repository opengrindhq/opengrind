/**
 * @param {number[]} xs
 * @param {number[]} ys
 * @return {number}
 */
function countSquares(xs, ys) {
    const n = xs.length;
    // One number for each place. A turned corner stays within 3000 of zero on both axes.
    const key = (x, y) => (x + 5000) * 10000 + (y + 5000);
    const points = new Set();
    for (let i = 0; i < n; i++) points.add(key(xs[i], ys[i]));
    let count = 0;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            if (i === j) continue;
            const dx = xs[j] - xs[i], dy = ys[j] - ys[i];
            // A quarter turn to the left makes the step (dx, dy) into (-dy, dx).
            const ax = xs[i] - dy, ay = ys[i] + dx;
            const bx = xs[j] - dy, by = ys[j] + dx;
            const found = points.has(key(ax, ay)) && points.has(key(bx, by));
            if (found) count++;
        }
    }
    // Each square is found once for each of its four sides, walked in one direction.
    return count / 4;
}
