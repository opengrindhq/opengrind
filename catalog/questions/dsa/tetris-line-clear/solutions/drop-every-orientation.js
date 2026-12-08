function maxLinesCleared(board, piece) {
    const W = 12;
    const height = board.length;
    const top = new Array(W).fill(0);
    const filled = new Array(height).fill(0);
    for (let r = 0; r < height; r++) {
        for (let c = 0; c < W; c++) {
            if (board[r][c] === 1) {
                top[c] = r + 1;
                filled[r]++;
            }
        }
    }
    const shapes = {
        I: [[0, 0], [0, 1], [0, 2], [0, 3]],
        O: [[0, 0], [0, 1], [1, 0], [1, 1]],
        T: [[0, 0], [0, 1], [0, 2], [1, 1]],
        L: [[0, 0], [0, 1], [0, 2], [1, 2]],
        J: [[0, 0], [0, 1], [0, 2], [1, 0]],
        S: [[0, 0], [0, 1], [1, 1], [1, 2]],
        Z: [[0, 1], [0, 2], [1, 0], [1, 1]],
    };
    let cells = shapes[piece];
    let best = 0;
    for (let k = 0; k < 4; k++) {
        cells = turn(cells);
        best = Math.max(best, bestFor(cells, top, filled, height, W));
    }
    return best;
}

function turn(cells) {
    const out = cells.map(([r, c]) => [c, -r]);
    const minR = Math.min(...out.map((p) => p[0]));
    const minC = Math.min(...out.map((p) => p[1]));
    return out.map(([r, c]) => [r - minR, c - minC]);
}

function bestFor(cells, top, filled, height, W) {
    const span = Math.max(...cells.map((p) => p[1]));
    let best = 0;
    for (let x = 0; x < W - span; x++) {
        const base = Math.max(...cells.map(([r, c]) => top[x + c] - r));
        const added = new Array(height + 4).fill(0);
        for (const [r] of cells) added[base + r] += 1;
        let lines = 0;
        for (let row = 0; row < height + 4; row++) {
            if (added[row] === 0) continue;
            const have = row < height ? filled[row] : 0;
            if (have + added[row] === W) lines++;
        }
        best = Math.max(best, lines);
    }
    return best;
}
