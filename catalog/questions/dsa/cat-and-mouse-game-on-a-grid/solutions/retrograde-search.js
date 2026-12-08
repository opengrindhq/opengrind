function canMouseWin(grid, catJump, mouseJump) {
    const MOUSE = 1, CAT = 2;
    const rows = grid.length, cols = grid[0].length;
    const cells = rows * cols;
    let food = -1, mouse = -1, cat = -1;
    const open = [];
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            const ch = grid[r][c];
            if (ch === '#') continue;
            const p = r * cols + c;
            open.push(p);
            if (ch === 'M') mouse = p;
            else if (ch === 'C') cat = p;
            else if (ch === 'F') food = p;
        }
    }
    const reach = (p, jump) => {
        const dr = [1, -1, 0, 0], dc = [0, 0, 1, -1];
        const r = Math.floor(p / cols), c = p % cols;
        const spots = [p];
        for (let d = 0; d < 4; d++) {
            for (let step = 1; step <= jump; step++) {
                const nr = r + dr[d] * step, nc = c + dc[d] * step;
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || grid[nr][nc] === '#') break;
                spots.push(nr * cols + nc);
            }
        }
        return spots;
    };
    const mouseMoves = new Array(cells), catMoves = new Array(cells);
    for (const p of open) {
        mouseMoves[p] = reach(p, mouseJump);
        catMoves[p] = reach(p, catJump);
    }
    const size = cells * cells * 2;
    const result = new Array(size).fill(0), degree = new Array(size).fill(0);
    const queue = [];
    for (const m of open) {
        for (const c of open) {
            for (let turn = 0; turn < 2; turn++) {
                const s = (m * cells + c) * 2 + turn;
                if (c === m || c === food) {
                    result[s] = CAT;
                    queue.push(s);
                } else if (m === food) {
                    result[s] = MOUSE;
                    queue.push(s);
                } else {
                    degree[s] = turn === 0 ? mouseMoves[m].length : catMoves[c].length;
                }
            }
        }
    }
    for (let head = 0; head < queue.length; head++) {
        const s = queue[head];
        const turn = s & 1;
        const pair = s >> 1;
        const m = Math.floor(pair / cells), c = pair % cells;
        const winner = result[s];
        if (turn === 1) {
            for (const m0 of mouseMoves[m]) {
                const p = (m0 * cells + c) * 2;
                if (result[p] !== 0) continue;
                if (winner === MOUSE) {
                    result[p] = MOUSE;
                    queue.push(p);
                } else if (--degree[p] === 0) {
                    result[p] = CAT;
                    queue.push(p);
                }
            }
        } else {
            for (const c0 of catMoves[c]) {
                const p = (m * cells + c0) * 2 + 1;
                if (result[p] !== 0) continue;
                if (winner === CAT) {
                    result[p] = CAT;
                    queue.push(p);
                } else if (--degree[p] === 0) {
                    result[p] = MOUSE;
                    queue.push(p);
                }
            }
        }
    }
    return result[(mouse * cells + cat) * 2] === MOUSE;
}
