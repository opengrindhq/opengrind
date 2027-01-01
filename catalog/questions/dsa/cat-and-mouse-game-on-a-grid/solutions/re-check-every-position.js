const MOUSE_TURN = 0, CAT_TURN = 1;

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

    // won[turn][mouse][cat] is 1 once the mouse is known to win from there. At first, only when it is on the food.
    const won = blank();
    for (const cat of openCells) {
        if (food >= 0 && cat !== food) won[MOUSE_TURN][food][cat] = won[CAT_TURN][food][cat] = 1;
    }

    while (true) {
        // Go over every position that is not won yet, using only what earlier sweeps found.
        const found = [];
        for (const mouse of openCells) {
            for (const cat of openCells) {
                if (mouse === cat || mouse === food || cat === food) continue;
                if (!won[MOUSE_TURN][mouse][cat]) {
                    // The mouse moves: one move into a won position is enough.
                    let goodMoves = 0;
                    for (const spot of mouseMoves[mouse]) goodMoves += won[CAT_TURN][spot][cat];
                    if (goodMoves > 0) found.push([MOUSE_TURN, mouse, cat]);
                }
                if (!won[CAT_TURN][mouse][cat]) {
                    // The cat moves: the mouse wins only if every cat move ends in a won position.
                    let goodMoves = 0;
                    for (const spot of catMoves[cat]) goodMoves += won[MOUSE_TURN][mouse][spot];
                    if (goodMoves === catMoves[cat].length) found.push([CAT_TURN, mouse, cat]);
                }
            }
        }
        if (found.length === 0) break;
        for (const [turn, mouse, cat] of found) won[turn][mouse][cat] = 1;
    }
    return won[MOUSE_TURN][mouseStart][catStart] === 1;
}
