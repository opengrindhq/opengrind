/**
 * @param {string} s
 * @return {string}
 */
function minimizeStringValue(s) {
    const counts = new Array(26).fill(0);
    for (const ch of s) {
        if (ch !== "?") counts[ch.charCodeAt(0) - 97]++;
    }
    const chosen = [];
    for (const ch of s) {
        if (ch !== "?") continue;
        // Strict comparison keeps the smallest letter on a tie.
        let letter = 0;
        for (let i = 1; i < 26; i++) {
            if (counts[i] < counts[letter]) letter = i;
        }
        const copies = counts[letter]; // one more of this letter costs `copies`
        counts[letter] = copies + 1;
        const pick = String.fromCharCode(97 + letter);
        chosen.push(pick);
    }
    // Sorted picks, placed in order, give the smallest string with these letter counts.
    const fill = [...chosen].sort();
    const out = [...s];
    let used = 0;
    for (let i = 0; i < s.length; i++) {
        if (s[i] === "?") out[i] = fill[used++];
    }
    return out.join("");
}
