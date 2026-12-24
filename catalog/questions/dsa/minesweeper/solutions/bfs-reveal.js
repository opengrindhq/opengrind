const OFFSETS = [[-1, -1], [-1, 0], [-1, 1], [0, -1], [0, 1], [1, -1], [1, 0], [1, 1]];

function updateBoard(board, click) {
    const rows = board.length, cols = board[0].length;
    const [r0, c0] = click;
    if (board[r0][c0] === 'M') {
        board[r0][c0] = 'X';
        return board;
    }
    const queue = [[r0, c0]];
    let front = 0;
    while (front < queue.length) {
        const [r, c] = queue[front++];
        const cell = board[r][c];
        if (cell !== 'E') continue;  // already opened through another blank
        const around = OFFSETS.map(([dr, dc]) => [r + dr, c + dc])
            .filter(([nr, nc]) => nr >= 0 && nr < rows && nc >= 0 && nc < cols);
        const mines = around.filter(([nr, nc]) => board[nr][nc] === 'M').length;
        if (mines > 0) {
            board[r][c] = String(mines);  // a digit stops here
            continue;
        }
        board[r][c] = 'B';
        const joined = around.filter(([nr, nc]) => board[nr][nc] === 'E');
        queue.push(...joined);
    }
    return board;
}
