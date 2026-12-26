/**
 * @param {string} s
 * @param {number[]} indices
 * @return {string}
 */
function restoreString(s, indices) {
    const out = new Array(s.length);
    for (let i = 0; i < s.length; i++) {
        const letter = s[i];
        const position = indices[i];
        out[position] = letter;
    }
    return out.join("");
}
