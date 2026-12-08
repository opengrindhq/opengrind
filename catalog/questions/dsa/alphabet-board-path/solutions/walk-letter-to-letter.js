/**
 * @param {string} target
 * @return {string}
 */
function alphabetBoardPath(target) {
    const out = [];
    let r = 0, c = 0;
    for (const ch of target) {
        const i = ch.charCodeAt(0) - 97;
        const tr = Math.floor(i / 5), tc = i % 5;
        const vert = (tr > r ? "D" : "U").repeat(Math.abs(tr - r));
        const horiz = (tc > c ? "R" : "L").repeat(Math.abs(tc - c));
        // z is alone in the sixth row under the first column, so reach its column before going down.
        out.push(tr === 5 ? horiz + vert : vert + horiz, "!");
        r = tr;
        c = tc;
    }
    return out.join("");
}
