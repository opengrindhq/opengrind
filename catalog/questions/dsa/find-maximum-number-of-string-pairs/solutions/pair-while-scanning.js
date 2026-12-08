/**
 * @param {string[]} words
 * @return {number}
 */
function maximumNumberOfStringPairs(words) {
    const waiting = new Set();
    let pairs = 0;
    for (const word of words) {
        const reverse = word.split("").reverse().join("");
        if (waiting.has(reverse)) {
            waiting.delete(reverse);
            pairs++;
        } else {
            waiting.add(word);
        }
    }
    return pairs;
}
