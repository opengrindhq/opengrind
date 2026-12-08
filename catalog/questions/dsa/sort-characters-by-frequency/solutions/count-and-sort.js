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
    return blocks.map(([ch, k]) => ch.repeat(k)).join("");
}
