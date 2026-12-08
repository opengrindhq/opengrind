const LINES = [[0, 1, 2], [3, 4, 5], [6, 7, 8], [0, 3, 6], [1, 4, 7], [2, 5, 8], [0, 4, 8], [2, 4, 6]];

function winner(cells) {
    for (const [a, b, c] of LINES) {
        if (cells[a] !== '_' && cells[a] === cells[b] && cells[b] === cells[c]) return cells[a];
    }
    return '_';
}

function value(cells, turn) {
    const w = winner(cells);
    if (w === 'X') return 1;
    if (w === 'O') return -1;
    let anyEmpty = false;
    let best = turn === 'X' ? -2 : 2;
    for (let i = 0; i < 9; i++) {
        if (cells[i] !== '_') continue;
        anyEmpty = true;
        cells[i] = turn;
        const v = value(cells, turn === 'X' ? 'O' : 'X');
        cells[i] = '_';
        best = turn === 'X' ? Math.max(best, v) : Math.min(best, v);
    }
    return anyEmpty ? best : 0;
}

function bestMove(board) {
    const cells = (board[0] + board[1] + board[2]).split('');
    let bestScore = -2, bestPos = -1;
    for (let i = 0; i < 9; i++) {
        if (cells[i] !== '_') continue;
        cells[i] = 'X';
        const score = value(cells, 'O');
        cells[i] = '_';
        if (score > bestScore) {
            bestScore = score;
            bestPos = i;
        }
    }
    return [bestScore, Math.floor(bestPos / 3), bestPos % 3];
}
