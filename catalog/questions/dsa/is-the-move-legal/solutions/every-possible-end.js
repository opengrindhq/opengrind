/**
 * @param {string[][]} board
 * @param {number} rMove
 * @param {number} cMove
 * @param {string} color
 * @return {boolean}
 */
function checkMove(board, rMove, cMove, color) {
    const other = color === 'W' ? 'B' : 'W';
    const ends = [];
    for (let r = 0; r < 8; r++) {
        for (let c = 0; c < 8; c++) {
            if (board[r][c] === color) ends.push([r, c]);
        }
    }
    for (const [rEnd, cEnd] of ends) {
        const down = rEnd - rMove, across = cEnd - cMove;
        const far = Math.max(Math.abs(down), Math.abs(across));
        const straight = down === 0 || across === 0 || Math.abs(down) === Math.abs(across);
        if (!straight || far < 2) continue;
        const dr = down / far, dc = across / far;
        const gap = far - 1;
        let filled = 0;
        for (let k = 1; k < far; k++) {
            const r = rMove + k * dr, c = cMove + k * dc;
            if (board[r][c] === other) filled++;
        }
        if (filled === gap) return true;
    }
    return false;
}
