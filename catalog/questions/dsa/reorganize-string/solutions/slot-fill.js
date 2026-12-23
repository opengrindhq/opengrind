/**
 * @param {string} s
 * @return {string}
 */
function reorganizeString(s) {
    const n = s.length;
    const counts = new Array(26).fill(0);
    for (const c of s) {
        counts[c.charCodeAt(0) - 97]++;
    }
    const most = Math.max(...counts);
    const limit = Math.floor((n + 1) / 2); // one copy for each pair of places, and one for a place left over
    if (most > limit) {
        return "";
    }
    // Letters ordered by how often they appear, most common first.
    const order = [...Array(26).keys()].sort((x, y) => counts[y] - counts[x]);
    const out = new Array(n);
    let slot = 0;
    // Most common letter first. Places 0, 2, 4, ... are filled before places 1, 3, 5, ...
    for (const letter of order) {
        for (let copy = 0; copy < counts[letter]; copy++) {
            out[slot] = String.fromCharCode(97 + letter);
            slot += 2;
            if (slot >= n) {
                slot = 1;
            }
        }
    }
    return out.join("");
}
