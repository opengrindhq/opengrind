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
        const len = out.length;
        // A new copy can only end where the last character just landed, so check the top of the stack.
        if (len >= m && out[len - 1] === part[m - 1] && out.slice(len - m).join("") === part) {
            out.length = len - m;
        }
    }
    return out.join("");
}
