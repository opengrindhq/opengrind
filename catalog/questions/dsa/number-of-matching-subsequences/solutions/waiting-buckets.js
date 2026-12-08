/**
 * @param {string} s
 * @param {string[]} words
 * @return {number}
 */
function numMatchingSubseq(s, words) {
    // waiting[c]: [word index, how many letters matched so far] for each word that needs the letter c next.
    const letterIndex = (c) => c.charCodeAt(0) - 97;
    const waiting = Array.from({ length: 26 }, () => []);
    words.forEach((word, w) => waiting[letterIndex(word[0])].push([w, 0]));
    let count = 0;
    for (const ch of s) {
        const moving = waiting[letterIndex(ch)];
        waiting[letterIndex(ch)] = [];
        for (const [w, matched] of moving) {
            const next = matched + 1;
            if (next === words[w].length) {
                count++;
            } else {
                waiting[letterIndex(words[w][next])].push([w, next]);
            }
        }
    }
    return count;
}
