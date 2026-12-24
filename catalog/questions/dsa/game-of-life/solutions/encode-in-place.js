function gameOfLife(board) {
    // The first bit keeps the old state; the second bit is the next state.
    const rows = board.length, cols = board[0].length;
    for (let r = 0; r < rows; r++) {
        const top = Math.max(r - 1, 0), bottom = Math.min(r + 1, rows - 1);
        for (let c = 0; c < cols; c++) {
            const left = Math.max(c - 1, 0), right = Math.min(c + 1, cols - 1);
            let live = 0;
            for (let rr = top; rr <= bottom; rr++)
                for (let cc = left; cc <= right; cc++)
                    if (rr !== r || cc !== c) live += board[rr][cc] & 1;
            const alive = board[r][c] & 1;
            const nextAlive = live === 3 || (alive === 1 && live === 2) ? 1 : 0;
            const both = alive + 2 * nextAlive;
            board[r][c] = both;
        }
    }
    for (let r = 0; r < rows; r++)
        for (let c = 0; c < cols; c++)
            board[r][c] >>= 1;  // drop the old state, keep the next
}
