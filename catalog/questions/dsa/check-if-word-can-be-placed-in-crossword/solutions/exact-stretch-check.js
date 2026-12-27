/**
 * @param {string[][]} board
 * @param {string} word
 * @return {boolean}
 */
function placeWordInCrossword(board, word) {
    return fitsAcross(board, word) || fitsDown(board, word);
}

function fitsAcross(board, word) {
    for (let row = 0; row < board.length; row++) {
        if (fitsInLine(board[row], word)) return true;
    }
    return false;
}

function fitsDown(board, word) {
    for (let col = 0; col < board[0].length; col++) {
        const column = board.map(cells => cells[col]);
        if (fitsInLine(column, word)) return true;
    }
    return false;
}

// A stretch ends at a blocked cell, or just past the last cell. The word must fill one exactly.
function fitsInLine(line, word) {
    let start = 0;
    for (let end = 0; end <= line.length; end++) {
        if (end === line.length || line[end] === "#") {
            const stretch = line.slice(start, end);
            const length = stretch.length;
            if (length === word.length) {
                const forwards = fills(stretch, word);
                const backwards = fills(stretch, word.split("").reverse().join(""));
                if (forwards || backwards) return true;
            }
            start = end + 1;
        }
    }
    return false;
}

function fills(stretch, letters) {
    for (let k = 0; k < stretch.length; k++) {
        const letter = letters[k];
        const cell = stretch[k];
        if (cell !== " " && cell !== letter) return false;
    }
    return true;
}
