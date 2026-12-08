/**
 * @param {number} m
 * @param {number} n
 * @param {number[][]} coordinates
 * @return {number[]}
 */
function countBlackBlocks(m, n, coordinates) {
    // Key is the block's top-left cell as a single number; value is how many black cells it holds.
    const touched = new Map();
    for (const [x, y] of coordinates) {
        for (let cx = x - 1; cx <= x; cx++) {
            for (let cy = y - 1; cy <= y; cy++) {
                if (cx >= 0 && cx < m - 1 && cy >= 0 && cy < n - 1) {
                    const key = cx * n + cy;
                    touched.set(key, (touched.get(key) || 0) + 1);
                }
            }
        }
    }
    const arr = [0, 0, 0, 0, 0];
    for (const count of touched.values()) arr[count]++;
    arr[0] = (m - 1) * (n - 1) - arr[1] - arr[2] - arr[3] - arr[4];
    return arr;
}
