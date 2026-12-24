/**
 * @param {string} s
 * @return {string}
 */
function removeDuplicates(s) {
    let changed = true;
    while (changed) {
        changed = false;
        const out = [];
        let i = 0;
        while (i < s.length) {
            if (i + 1 < s.length && s[i] === s[i + 1]) {
                i += 2;
                changed = true;
            } else {
                out.push(s[i]);
                i += 1;
            }
        }
        s = out.join("");
    }
    return s;
}
