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
        let best = 0;
        for (let i = 1; i < 26; i++) {
            if (counts[i] < counts[best]) best = i;
        }
        chosen.push(best);
        counts[best]++;
    }
    chosen.sort((a, b) => a - b);
    let next = 0;
    let out = "";
    for (const ch of s) {
        out += ch === "?" ? String.fromCharCode(97 + chosen[next++]) : ch;
    }
    return out;
}
