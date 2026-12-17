/**
 * @param {string[][]} board
 * @param {string} word
 * @return {boolean}
 */
function exist(board, word) {
    const rows = board.length, cols = board[0].length;

    // Build every path of the word's length that starts with these cells, and compare each whole one.
    const extend = (path) => {
        if (path.length === word.length) {
            const letters = path.map(([r, c]) => board[r][c]).join('');
            return letters === word;
        }
        const [r, c] = path[path.length - 1];
        for (const [nr, nc] of [[r + 1, c], [r - 1, c], [r, c + 1], [r, c - 1]]) {
            if (nr < 0 || nc < 0 || nr >= rows || nc >= cols) continue;
            if (path.some(([y, x]) => y === nr && x === nc)) continue;
            if (extend([...path, [nr, nc]])) return true;
        }
        return false;
    };

    for (let r = 0; r < rows; r++)
        for (let c = 0; c < cols; c++)
            if (extend([[r, c]])) return true;
    return false;
}
