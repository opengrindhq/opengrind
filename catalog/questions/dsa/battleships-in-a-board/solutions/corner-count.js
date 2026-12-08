function countBattleships(board) {
    let count = 0;
    for (let r = 0; r < board.length; r++) {
        for (let c = 0; c < board[r].length; c++) {
            if (board[r][c] !== 'X') continue;
            const aboveIsShip = r > 0 && board[r - 1][c] === 'X';
            const leftIsShip = c > 0 && board[r][c - 1] === 'X';
            if (!aboveIsShip && !leftIsShip) count++;
        }
    }
    return count;
}
