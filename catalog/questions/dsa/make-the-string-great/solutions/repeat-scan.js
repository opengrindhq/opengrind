/**
 * @param {string} s
 * @return {string}
 */
function makeGood(s) {
    let changed = true;
    while (changed) {
        changed = false;
        for (let i = 0; i < s.length - 1; i++) {
            if (s[i] !== s[i + 1] && s[i].toLowerCase() === s[i + 1].toLowerCase()) {
                s = s.slice(0, i) + s.slice(i + 2);
                changed = true;
                break;
            }
        }
    }
    return s;
}
