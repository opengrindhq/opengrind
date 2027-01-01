/**
 * @param {number} m
 * @param {number} n
 * @param {number[][]} coordinates
 * @return {number[]}
 */
function countBlackBlocks(m, n, coordinates) {
    const rows = m - 1, cols = n - 1;  // a block's top-left corner fits in this many rows and columns
    // Key is the block's top-left cell as a single number; value is how many black cells it holds.
    const touched = new Map();
    for (const [x, y] of coordinates) {
        for (let cx = x - 1; cx <= x; cx++) {
            for (let cy = y - 1; cy <= y; cy++) {
                if (cx >= 0 && cx < rows && cy >= 0 && cy < cols) {
                    const key = cx * n + cy;
                    const tally = (touched.get(key) || 0) + 1;
                    touched.set(key, tally);
                }
            }
        }
    }
    const arr = [0, 0, 0, 0, 0];
    for (const count of touched.values()) arr[count]++;
    let withBlack = 0;  // blocks that hold at least one black cell
    for (let held = 1; held <= 4; held++) withBlack += arr[held];
    arr[0] = rows * cols - withBlack;
    return arr;
}
