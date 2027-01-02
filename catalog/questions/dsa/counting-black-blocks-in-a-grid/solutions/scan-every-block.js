/**
 * @param {number} m
 * @param {number} n
 * @param {number[][]} coordinates
 * @return {number[]}
 */
function countBlackBlocks(m, n, coordinates) {
    // Each black cell is kept as a single number, row * n + column.
    const black = new Set();
    for (const [x, y] of coordinates) black.add(x * n + y);
    const arr = [0, 0, 0, 0, 0];
    for (let x = 0; x < m - 1; x++) {
        for (let y = 0; y < n - 1; y++) {
            const count = Number(black.has(x * n + y)) + Number(black.has((x + 1) * n + y))
                        + Number(black.has(x * n + y + 1)) + Number(black.has((x + 1) * n + y + 1));
            arr[count]++;
        }
    }
    return arr;
}
