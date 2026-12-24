/**
 * @param {string[]} words
 * @return {string[][]}
 */
function wordSquares(words) {
    const size = words[0].length;
    const squares = [];
    const rows = [];
    const extend = () => {
        const k = rows.length;
        if (k === size) {
            const square = [...rows];
            squares.push(square);
            return;
        }
        // Row k must start with the letters that column k already holds.
        let prefix = "";
        for (const row of rows) prefix += row[k];
        for (const word of words) {
            if (word.startsWith(prefix)) {
                rows.push(word);
                extend();
                rows.pop();
            }
        }
    };
    extend();
    return squares;
}
