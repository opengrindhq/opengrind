const JUMPS = [[-2, 1], [-2, -1], [1, -2], [-1, -2]];

// true when the player about to move from (x, y) can force a win.
function wins(x, y) {
    const moves = JUMPS.filter(([dx, dy]) => x + dx >= 1 && x + dx <= 15 && y + dy >= 1 && y + dy <= 15);
    let canWin = false;
    for (const [dx, dy] of moves) {
        const nx = x + dx, ny = y + dy;
        if (!wins(nx, ny)) {
            canWin = true;
            break;
        }
    }
    return canWin;
}

function winners(xs, ys) {
    return xs.map((x, i) => (wins(x, ys[i]) ? "First" : "Second"));
}
