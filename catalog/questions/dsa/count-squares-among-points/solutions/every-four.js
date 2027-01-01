/**
 * @param {number[]} xs
 * @param {number[]} ys
 * @return {number}
 */
function countSquares(xs, ys) {
    const n = xs.length;
    const gap = (p, q) => (xs[p] - xs[q]) ** 2 + (ys[p] - ys[q]) ** 2;
    let count = 0;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            for (let k = j + 1; k < n; k++) {
                for (let l = k + 1; l < n; l++) {
                    const gaps = [gap(i, j), gap(i, k), gap(i, l), gap(j, k), gap(j, l), gap(k, l)];
                    gaps.sort((a, b) => a - b);
                    const side = gaps[0], diagonal = gaps[5];
                    if (gaps[3] === side && gaps[4] === diagonal && diagonal === 2 * side) count++;
                }
            }
        }
    }
    return count;
}
