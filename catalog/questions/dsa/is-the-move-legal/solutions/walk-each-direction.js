/**
 * @param {string[][]} board
 * @param {number} rMove
 * @param {number} cMove
 * @param {string} color
 * @return {boolean}
 */
function checkMove(board, rMove, cMove, color) {
    const other = color === 'W' ? 'B' : 'W';
    for (let dr = -1; dr <= 1; dr++) {
        for (let dc = -1; dc <= 1; dc++) {
            if (dr === 0 && dc === 0) continue;
            let r = rMove + dr, c = cMove + dc, passed = 0;
            while (r >= 0 && r < 8 && c >= 0 && c < 8 && board[r][c] === other) {
                r += dr;
                c += dc;
                passed++;
            }
            if (passed > 0 && r >= 0 && r < 8 && c >= 0 && c < 8 && board[r][c] === color) return true;
        }
    }
    return false;
}
