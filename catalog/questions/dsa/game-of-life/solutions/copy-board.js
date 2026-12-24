function gameOfLife(board) {
    const rows = board.length, cols = board[0].length;
    const old = board.map(row => row.slice());  // every count reads this, and nothing writes to it
    for (let r = 0; r < rows; r++) {
        const top = Math.max(r - 1, 0), bottom = Math.min(r + 1, rows - 1);
        for (let c = 0; c < cols; c++) {
            const left = Math.max(c - 1, 0), right = Math.min(c + 1, cols - 1);
            let live = 0;
            for (let rr = top; rr <= bottom; rr++)
                for (let cc = left; cc <= right; cc++)
                    if (rr !== r || cc !== c) live += old[rr][cc];
            const alive = old[r][c];
            if (live === 3 || (alive === 1 && live === 2)) board[r][c] = 1;
            else board[r][c] = 0;
        }
    }
}
