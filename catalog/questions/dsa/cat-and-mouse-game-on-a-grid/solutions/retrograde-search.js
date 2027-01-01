const UNDECIDED = 0, MOUSE_WINS = 1, CAT_WINS = 2;

// The cells where an animal on `start` can end its turn: the same cell, or 1 to `jump` cells along one line.
function reach(grid, start, jump) {
    const rows = grid.length, cols = grid[0].length;
    const row = Math.floor(start / cols), col = start % cols;
    const spots = [start];
    for (const [dr, dc] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) {
        for (let step = 1; step <= jump; step++) {
            const r = row + dr * step, c = col + dc * step;
            if (r < 0 || r >= rows || c < 0 || c >= cols || grid[r][c] === '#') break;
            spots.push(r * cols + c);
        }
    }
    return spots;
}

function canMouseWin(grid, catJump, mouseJump) {
    // The cell at row r, column c gets the number r * cols + c.
    const text = grid.join('');
    const cells = text.length;
    const food = text.indexOf('F'), mouseStart = text.indexOf('M'), catStart = text.indexOf('C');
    const openCells = [], mouseMoves = [], catMoves = [];
    for (let cell = 0; cell < cells; cell++) {
        if (text[cell] !== '#') openCells.push(cell);
        mouseMoves.push(reach(grid, cell, mouseJump));
        catMoves.push(reach(grid, cell, catJump));
    }
    const blank = () => [0, 1].map(() => Array.from({ length: cells }, () => new Array(cells).fill(0)));

    // A position is turn, mouse, cat. Turn 0: the mouse moves next; turn 1: the cat moves next.
    const result = blank();
    const movesLeft = blank();
    const queue = [];
    for (const mouse of openCells) {
        for (const cat of openCells) {
            for (let turn = 0; turn < 2; turn++) {
                movesLeft[turn][mouse][cat] = turn === 0 ? mouseMoves[mouse].length : catMoves[cat].length;
                if (cat === mouse || cat === food) result[turn][mouse][cat] = CAT_WINS;
                else if (mouse === food) result[turn][mouse][cat] = MOUSE_WINS;
                if (result[turn][mouse][cat] !== UNDECIDED) queue.push([mouse, cat, turn]);
            }
        }
    }

    // `queue` grows while this loop walks it: first settled, first looked at.
    for (const [mouse, cat, turn] of queue) {
        const winner = result[turn][mouse][cat];
        if (turn === 1) {
            // The mouse has just moved here from `before`, so settle the position it moved from.
            for (const before of mouseMoves[mouse]) {
                if (result[0][before][cat] !== UNDECIDED) continue;
                movesLeft[0][before][cat]--;
                if (winner === MOUSE_WINS || movesLeft[0][before][cat] === 0) {
                    result[0][before][cat] = winner;
                    queue.push([before, cat, 0]);
                }
            }
        } else {
            // The cat has just moved here from `before`, so settle the position it moved from.
            for (const before of catMoves[cat]) {
                if (result[1][mouse][before] !== UNDECIDED) continue;
                movesLeft[1][mouse][before]--;
                if (winner === CAT_WINS || movesLeft[1][mouse][before] === 0) {
                    result[1][mouse][before] = winner;
                    queue.push([mouse, before, 1]);
                }
            }
        }
    }

    // A position still undecided is one where the mouse can't force its way to the food, so the cat wins it.
    return result[0][mouseStart][catStart] === MOUSE_WINS;
}
