/**
 * @param {string} s1
 * @param {string} s2
 * @return {string[]}
 */
function uncommonFromSentences(s1, s2) {
    const counts = new Map();
    for (const word of (s1 + " " + s2).split(" ")) {
        counts.set(word, (counts.get(word) || 0) + 1);
    }
    const result = [];
    for (const [word, count] of counts) {
        if (count === 1) result.push(word);
    }
    return result;
}
