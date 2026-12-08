function numRookCaptures(board) {
    const rows = board.length, cols = board[0].length;
    let r0 = 0, c0 = 0;
    for (let r = 0; r < rows; r++)
        for (let c = 0; c < cols; c++)
            if (board[r][c] === 'R') { r0 = r; c0 = c; }
    let captures = 0;
    for (const [dr, dc] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) {
        let r = r0 + dr, c = c0 + dc;
        while (r >= 0 && r < rows && c >= 0 && c < cols) {
            if (board[r][c] === 'p') { captures++; break; }
            if (board[r][c] === 'B') break;
            r += dr;
            c += dc;
        }
    }
    return captures;
}
