/**
 * @param {string[]} words
 * @return {number}
 */
function minimizeConcatenatedLength(words) {
    // The two touching letters become one when they match.
    const join = (x, y) => (x[x.length - 1] === y[0] ? x + y.slice(1) : x + y);
    let strings = [words[0]];
    for (const word of words.slice(1)) {
        const grown = [];
        for (const s of strings) {
            grown.push(join(s, word)); // the word goes on the right
            grown.push(join(word, s)); // the word goes on the left
        }
        strings = grown;
    }
    let shortest = Infinity;
    for (const s of strings) shortest = Math.min(shortest, s.length);
    return shortest;
}
