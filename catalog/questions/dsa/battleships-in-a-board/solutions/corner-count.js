function countBattleships(board) {
    let count = 0;
    for (let r = 0; r < board.length; r++) {
        for (let c = 0; c < board[r].length; c++) {
            if (board[r][c] !== 'X') continue;
            const above = r > 0 && board[r - 1][c] === 'X';
            const left = c > 0 && board[r][c - 1] === 'X';
            if (!above && !left) count++;
        }
    }
    return count;
}
