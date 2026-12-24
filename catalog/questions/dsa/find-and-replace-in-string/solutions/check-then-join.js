/**
 * @param {string} s
 * @param {number[]} indices
 * @param {string[]} sources
 * @param {string[]} targets
 * @return {string}
 */
function findReplaceString(s, indices, sources, targets) {
    // Start position -> [length of the source, target], only for edits whose source really is there in s.
    const edits = new Map();
    for (let j = 0; j < indices.length; j++) {
        const matched = s.startsWith(sources[j], indices[j]);
        if (matched) {
            edits.set(indices[j], [sources[j].length, targets[j]]);
        }
    }
    const ordered = [...edits].sort((a, b) => a[0] - b[0]); // by start position
    const pieces = [];
    let pos = 0; // everything in s before pos is already dealt with
    for (const [start, [length, newText]] of ordered) {
        const end = start + length;
        const untouched = s.slice(pos, start);
        pieces.push(untouched);
        pos = end; // past the source
        pieces.push(newText);
    }
    const untouched = s.slice(pos);
    pieces.push(untouched);
    return pieces.join("");
}
