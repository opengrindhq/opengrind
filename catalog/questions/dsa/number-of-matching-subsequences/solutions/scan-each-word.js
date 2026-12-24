/**
 * @param {string} s
 * @param {string[]} words
 * @return {number}
 */
function numMatchingSubseq(s, words) {
    let count = 0;
    for (const word of words) {
        let matched = 0;
        for (const ch of s) {
            const needed = matched < word.length ? word[matched] : ""; // empty once the word is complete
            if (ch === needed) {
                matched++;
            }
        }
        if (matched === word.length) {
            count++;
        }
    }
    return count;
}
