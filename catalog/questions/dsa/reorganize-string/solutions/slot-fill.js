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
    if (Math.max(...counts) > Math.floor((n + 1) / 2)) {
        return "";
    }
    // Letters ordered by how often they appear, most common first.
    const order = [...Array(26).keys()].sort((x, y) => counts[y] - counts[x]);
    const out = new Array(n);
    let slot = 0;
    for (const letter of order) {
        for (let t = 0; t < counts[letter]; t++) {
            out[slot] = String.fromCharCode(97 + letter);
            slot += 2;
            if (slot >= n) {
                slot = 1;
            }
        }
    }
    return out.join("");
}
