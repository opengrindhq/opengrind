/**
 * @param {string} s
 * @return {string}
 */
function frequencySort(s) {
    const counts = new Map();
    for (const ch of s) {
        counts.set(ch, (counts.get(ch) || 0) + 1);
    }
    // Most copies first; each character is written out as one block.
    const blocks = [...counts.entries()].sort((a, b) => b[1] - a[1]);
    const out = [];
    for (const [ch, copies] of blocks) {
        out.push(ch.repeat(copies));
    }
    return out.join("");
}
