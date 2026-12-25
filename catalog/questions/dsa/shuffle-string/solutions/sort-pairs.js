/**
 * @param {string} s
 * @param {number[]} indices
 * @return {string}
 */
function restoreString(s, indices) {
    // Each pair is a new position and its letter, so sorting puts the positions in order.
    const pairs = [];
    for (let i = 0; i < s.length; i++) {
        pairs.push([indices[i], s[i]]);
    }
    pairs.sort((a, b) => a[0] - b[0]);
    const out = [];
    for (let i = 0; i < pairs.length; i++) {
        const letter = pairs[i][1];
        out.push(letter);
    }
    return out.join("");
}
