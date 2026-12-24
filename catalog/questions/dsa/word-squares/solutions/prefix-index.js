/**
 * @param {string[]} words
 * @return {string[][]}
 */
function wordSquares(words) {
    const size = words[0].length;
    // Every word filed under each of its prefixes, so a row can be looked up by the letters it must start with.
    const byPrefix = new Map();
    for (const word of words) {
        for (let end = 0; end <= size; end++) {
            const key = word.slice(0, end);
            if (!byPrefix.has(key)) byPrefix.set(key, []);
            byPrefix.get(key).push(word);
        }
    }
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
        const candidates = byPrefix.get(prefix) || [];
        for (const word of candidates) {
            rows.push(word);
            extend();
            rows.pop();
        }
    };
    extend();
    return squares;
}
