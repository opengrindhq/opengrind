/**
 * @param {string} s
 * @return {string}
 */
function removeDuplicates(s) {
    const seen = new Array(26).fill(false);
    let out = "";
    for (let i = 0; i < s.length; i++) {
        const ch = s[i];
        const letter = ch.charCodeAt(0) - 97;
        if (!seen[letter]) {
            seen[letter] = true;
            out += ch;
        }
    }
    return out;
}
