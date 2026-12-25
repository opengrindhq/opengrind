/**
 * @param {string} s
 * @param {string} part
 * @return {string}
 */
function removeOccurrences(s, part) {
    const out = [];
    const m = part.length;
    for (const ch of s) {
        out.push(ch);
        // A copy is complete only when its last letter lands, so look at the top m letters (or all, if fewer).
        const start = Math.max(0, out.length - m);
        const top = out.slice(start).join("");
        if (top === part) {
            out.length = start;
        }
    }
    return out.join("");
}
