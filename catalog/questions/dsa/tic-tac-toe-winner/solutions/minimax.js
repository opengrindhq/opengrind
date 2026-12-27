const LINES = [[0, 1, 2], [3, 4, 5], [6, 7, 8], [0, 3, 6], [1, 4, 7], [2, 5, 8], [0, 4, 8], [2, 4, 6]];

function winner(cells) {
    for (const [a, b, c] of LINES) {
        if (cells[a] !== '_' && cells[a] === cells[b] && cells[b] === cells[c]) return cells[a];
    }
    return '_';
}

// The score X ends with from this board, when both players play perfectly.
function value(cells, turn) {
    const won = winner(cells);
    if (won === 'X') return 1;
    if (won === 'O') return -1;
    let full = true;
    let best = turn === 'X' ? -2 : 2;  // outside any real score
    for (let i = 0; i < 9; i++) {
        if (cells[i] !== '_') continue;
        full = false;
        cells[i] = turn;
        const reply = value(cells, turn === 'X' ? 'O' : 'X');
        cells[i] = '_';
        best = turn === 'X' ? Math.max(best, reply) : Math.min(best, reply);
    }
    return full ? 0 : best;  // a full board with no line is a draw
}

function bestMove(board) {
    const cells = board.join('').split('');
    let bestScore = -2, bestRow = -1, bestCol = -1;  // below any real score
    for (let spot = 0; spot < 9; spot++) {
        if (cells[spot] !== '_') continue;
        const row = Math.floor(spot / 3), col = spot % 3;
        cells[spot] = 'X';
        const score = value(cells, 'O');
        cells[spot] = '_';
        // Only a higher score replaces the best, so a tie keeps the earlier square.
        if (score > bestScore) {
            bestScore = score;
            bestRow = row;
            bestCol = col;
        }
    }
    return [bestScore, bestRow, bestCol];
}
