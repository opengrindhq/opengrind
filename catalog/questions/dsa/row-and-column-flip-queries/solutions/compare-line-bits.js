/**
 * @param {number} m
 * @param {number} n
 * @param {number[][]} queries
 * @return {number[]}
 */
function flipQueries(m, n, queries) {
    // 1 for a line flipped an odd number of times, 0 for any other. Slot 0 is unused.
    const rowBit = new Array(m + 1).fill(0);
    const colBit = new Array(n + 1).fill(0);
    const out = [];
    for (const [kind, axis, idx] of queries) {
        if (kind === 1) {
            if (axis === 0) {
                rowBit[idx] ^= 1;
            } else {
                colBit[idx] ^= 1;
            }
        } else {
            // A cell is 0 when its row bit equals its column bit.
            let zeros = 0;
            if (axis === 0) {
                for (let c = 1; c <= n; c++) if (colBit[c] === rowBit[idx]) zeros++;
            } else {
                for (let r = 1; r <= m; r++) if (rowBit[r] === colBit[idx]) zeros++;
            }
            out.push(zeros);
        }
    }
    return out;
}
