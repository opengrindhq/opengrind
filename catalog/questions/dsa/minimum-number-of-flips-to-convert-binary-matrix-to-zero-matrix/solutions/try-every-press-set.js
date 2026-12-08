/**
 * @param {number[][]} mat
 * @return {number}
 */
function minFlips(mat) {
    const m = mat.length, n = mat[0].length;
    const cells = m * n;
    // Bit k stands for cell k. effect[k] has the bits of every cell that pressing cell k flips.
    const effect = [];
    const offsets = [[0, 0], [1, 0], [-1, 0], [0, 1], [0, -1]];
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            let bits = 0;
            for (const [di, dj] of offsets) {
                const r = i + di, c = j + dj;
                if (r >= 0 && r < m && c >= 0 && c < n) bits |= 1 << (r * n + c);
            }
            effect.push(bits);
        }
    }
    let ones = 0;
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (mat[i][j]) ones |= 1 << (i * n + j);
        }
    }
    let best = -1;
    for (let presses = 0; presses < (1 << cells); presses++) {
        let flipped = 0, count = 0;
        for (let k = 0; k < cells; k++) {
            if ((presses >> k) & 1) {
                flipped ^= effect[k];
                count++;
            }
        }
        // Pressing a cell twice cancels out, so each cell is pressed once or not at all.
        if (flipped === ones && (best === -1 || count < best)) best = count;
    }
    return best;
}
