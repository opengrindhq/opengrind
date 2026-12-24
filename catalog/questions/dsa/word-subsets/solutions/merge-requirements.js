/**
 * @param {string[]} words1
 * @param {string[]} words2
 * @return {string[]}
 */
function wordSubsets(words1, words2) {
    // need[c]: the most copies of letter c that any single word in words2 asks for.
    const need = new Array(26).fill(0);
    for (const b of words2) {
        const counts = new Array(26).fill(0);
        for (const ch of b) counts[ch.charCodeAt(0) - 97]++;
        for (let c = 0; c < 26; c++) need[c] = Math.max(need[c], counts[c]);
    }
    const out = [];
    for (const a of words1) {
        const have = new Array(26).fill(0);
        for (const ch of a) have[ch.charCodeAt(0) - 97]++;
        const ok = need.every((asks, c) => have[c] >= asks); // enough copies of every letter
        if (ok) out.push(a);
    }
    return out;
}
