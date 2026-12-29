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
        const rows = Math.abs(tr - r), cols = Math.abs(tc - c);
        const vert = (tr > r ? "D" : "U").repeat(rows);
        const horiz = (tc > c ? "R" : "L").repeat(cols);
        // z is alone in the sixth row under the first column, so reach its column before going down.
        const route = tr === 5 ? horiz + vert : vert + horiz;
        out.push(route + "!");
        r = tr;
        c = tc;
    }
    return out.join("");
}
