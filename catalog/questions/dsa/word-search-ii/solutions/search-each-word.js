/**
 * @param {string[][]} board
 * @param {string[]} words
 * @return {string[]}
 */
function findWords(board, words) {
    const rows = board.length, cols = board[0].length;
    const seen = Array.from({ length: rows }, () => Array(cols).fill(false));

    function walk(r, c, word, i) {
        if (board[r][c] !== word[i]) return false;
        const matched = i + 1;  // letters of the word spelled so far
        if (matched === word.length) return true;
        seen[r][c] = true;
        let spelled = false;
        for (const [nr, nc] of [[r - 1, c], [r + 1, c], [r, c - 1], [r, c + 1]]) {
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !seen[nr][nc] && walk(nr, nc, word, matched)) {
                spelled = true;
                break;
            }
        }
        seen[r][c] = false;
        return spelled;
    }

    function onBoard(word) {
        for (let r = 0; r < rows; r++) {
            for (let c = 0; c < cols; c++) {
                if (walk(r, c, word, 0)) return true;
            }
        }
        return false;
    }

    const found = [];
    for (const word of words) {
        if (onBoard(word)) found.push(word);
    }
    return found;
}
