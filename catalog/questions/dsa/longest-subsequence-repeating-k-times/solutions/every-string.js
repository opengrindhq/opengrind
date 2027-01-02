/**
 * @param {string} s
 * @param {number} k
 * @return {string}
 */
function longestSubsequenceRepeatedK(s, k) {
    const counts = new Array(26).fill(0);
    for (const ch of s) counts[ch.charCodeAt(0) - 97]++;
    // Only letters that appear at least k times can be part of an answer.
    const letters = [];
    for (let c = 0; c < 26; c++) {
        if (counts[c] >= k) letters.push(String.fromCharCode(97 + c));
    }
    let best = "";
    let level = [""];
    // An answer of this length uses length * k letters of s.
    for (let length = 1; length <= Math.floor(s.length / k); length++) {
        const longer = [];
        for (const seq of level) {
            for (const ch of letters) {
                const cand = seq + ch;
                longer.push(cand);
                const fits = isSubsequence(cand.repeat(k), s);
                if (fits && (cand.length > best.length || cand > best)) best = cand;
            }
        }
        level = longer;
    }
    return best;
}

// Whether the letters of wanted are all in s, in order. Each one is looked for only after the one before it.
function isSubsequence(wanted, s) {
    let found = 0;
    for (const ch of s) {
        if (found < wanted.length && ch === wanted[found]) found++;
    }
    return found === wanted.length;
}
