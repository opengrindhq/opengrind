/**
 * @param {string} s
 * @param {number[]} indices
 * @return {string}
 */
function restoreString(s, indices) {
    const out = new Array(s.length);
    for (let i = 0; i < s.length; i++) {
        out[indices[i]] = s[i];
    }
    return out.join("");
}
