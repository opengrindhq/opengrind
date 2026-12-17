/**
 * @param {string[][]} board
 * @param {string} word
 * @return {boolean}
 */
function exist(board, word) {
    const rows = board.length, cols = board[0].length;

    const search = (r, c, i) => {
        if (r < 0 || c < 0 || r >= rows || c >= cols) return false;
        const wanted = word[i], letter = board[r][c];
        if (letter !== wanted) return false;  // a cell in use holds '#', so it fails here too
        if (i === word.length - 1) return true;
        board[r][c] = '#';  // in use on this path
        const found = search(r + 1, c, i + 1) || search(r - 1, c, i + 1) ||
                      search(r, c + 1, i + 1) || search(r, c - 1, i + 1);
        board[r][c] = letter;  // free the cell again when this branch fails
        return found;
    };

    for (let r = 0; r < rows; r++)
        for (let c = 0; c < cols; c++)
            if (search(r, c, 0)) return true;
    return false;
}
