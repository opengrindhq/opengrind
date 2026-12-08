/**
 * @param {string} s
 * @param {number[]} indices
 * @param {string[]} sources
 * @param {string[]} targets
 * @return {string}
 */
function findReplaceString(s, indices, sources, targets) {
    // Start index -> [length of the source, target], only for edits whose source really is there.
    const edits = new Map();
    for (let j = 0; j < indices.length; j++) {
        if (s.startsWith(sources[j], indices[j])) {
            edits.set(indices[j], [sources[j].length, targets[j]]);
        }
    }
    const starts = [...edits.keys()].sort((a, b) => a - b);
    let out = "";
    let pos = 0;
    for (const i of starts) {
        const [length, target] = edits.get(i);
        out += s.slice(pos, i) + target;
        pos = i + length;
    }
    return out + s.slice(pos);
}
