function updateBoard(board, click) {
    const m = board.length, n = board[0].length;
    const steps = [[-1, -1], [-1, 0], [-1, 1], [0, -1], [0, 1], [1, -1], [1, 0], [1, 1]];
    const [r0, c0] = click;
    if (board[r0][c0] === 'M') {
        board[r0][c0] = 'X';
        return board;
    }
    const todo = [[r0, c0]];
    let next = 0;
    while (next < todo.length) {
        const [r, c] = todo[next++];
        if (board[r][c] !== 'E') continue;  // already opened through another blank
        let mines = 0;
        for (const [dr, dc] of steps) {
            const nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < m && nc >= 0 && nc < n && board[nr][nc] === 'M') mines++;
        }
        if (mines > 0) {
            board[r][c] = String(mines);
            continue;
        }
        board[r][c] = 'B';
        for (const [dr, dc] of steps) {
            const nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < m && nc >= 0 && nc < n && board[nr][nc] === 'E') todo.push([nr, nc]);
        }
    }
    return board;
}
