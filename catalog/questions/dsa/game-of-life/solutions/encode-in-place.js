function gameOfLife(board) {
    const rows = board.length, cols = board[0].length;
    // Bit 0 holds the old state; bit 1 is set where the cell is alive next.
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            let live = 0;
            for (let dr = -1; dr <= 1; dr++) {
                for (let dc = -1; dc <= 1; dc++) {
                    if (dr === 0 && dc === 0) continue;
                    const rr = r + dr, cc = c + dc;
                    if (rr >= 0 && rr < rows && cc >= 0 && cc < cols) live += board[rr][cc] & 1;
                }
            }
            const alive = board[r][c] & 1;
            if (live === 3 || (alive === 1 && live === 2)) board[r][c] |= 2;
        }
    }
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            board[r][c] >>= 1;
        }
    }
}
