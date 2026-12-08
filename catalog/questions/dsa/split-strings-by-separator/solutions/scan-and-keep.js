/**
 * @param {string[]} words
 * @param {string} separator
 * @return {string[]}
 */
function splitWordsBySeparator(words, separator) {
    const result = [];
    for (const word of words) {
        let piece = "";
        for (const ch of word) {
            if (ch === separator) {
                if (piece) result.push(piece);
                piece = "";
            } else {
                piece += ch;
            }
        }
        if (piece) result.push(piece);
    }
    return result;
}
