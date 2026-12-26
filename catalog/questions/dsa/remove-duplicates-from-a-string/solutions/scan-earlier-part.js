/**
 * @param {string} s
 * @return {string}
 */
function removeDuplicates(s) {
    let out = "";
    for (let i = 0; i < s.length; i++) {
        const ch = s[i];
        let j = 0;
        while (j < i && s[j] !== ch) {
            j++;
        }
        if (j === i) {
            out += ch;
        }
    }
    return out;
}
