/**
 * @param {string[]} words
 * @return {number}
 */
function minimumLengthEncoding(words) {
    const alive = new Set(words);
    for (const word of words) {
        // Every shorter ending of a word is already written inside it, so it needs no spot of its own.
        for (let start = 1; start < word.length; start++) {
            const ending = word.slice(start);
            alive.delete(ending);
        }
    }
    let total = 0;
    for (const word of alive) {
        total += word.length + 1;
    }
    return total;
}
