/**
 * @param {string[][]} board
 * @param {string} word
 * @return {boolean}
 */
function placeWordInCrossword(board, word) {
    const m = board.length, n = board[0].length;
    for (const row of board) {
        if (fitsInLine(row, word)) return true;
    }
    for (let j = 0; j < n; j++) {
        const column = [];
        for (let i = 0; i < m; i++) column.push(board[i][j]);
        if (fitsInLine(column, word)) return true;
    }
    return false;
}

// Splits the line at blocked cells; the word must fill one whole stretch, read either way.
function fitsInLine(line, word) {
    let start = 0;
    for (let end = 0; end <= line.length; end++) {
        if (end === line.length || line[end] === "#") {
            const stretch = line.slice(start, end);
            if (stretch.length === word.length &&
                (fills(stretch, word) || fills(stretch, word.split("").reverse().join("")))) {
                return true;
            }
            start = end + 1;
        }
    }
    return false;
}

function fills(stretch, word) {
    for (let k = 0; k < word.length; k++) {
        if (stretch[k] !== " " && stretch[k] !== word[k]) return false;
    }
    return true;
}
