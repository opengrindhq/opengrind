const JUMPS = [[-2, 1], [-2, -1], [1, -2], [-1, -2]];

// true when the player about to move from (x, y) can force a win.
function wins(x, y, known) {
    if (known[x][y] !== null) return known[x][y];
    const moves = JUMPS.filter(([dx, dy]) => x + dx >= 1 && x + dx <= 15 && y + dy >= 1 && y + dy <= 15);
    let canWin = false;
    for (const [dx, dy] of moves) {
        const nx = x + dx, ny = y + dy;
        if (!wins(nx, ny, known)) {
            canWin = true;
            break;
        }
    }
    known[x][y] = canWin;
    return canWin;
}

function winners(xs, ys) {
    const known = Array.from({length: 16}, () => new Array(16).fill(null));
    return xs.map((x, i) => (wins(x, ys[i], known) ? "First" : "Second"));
}
