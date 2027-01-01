/**
 * @param {string[]} strs
 * @return {number}
 */
function maximumValue(strs) {
    let best = 0;
    for (const s of strs) {
        let value = 0;
        for (const c of s) {
            if (c < '0' || c > '9') {
                value = s.length; // a letter: the length rule, whatever came before
                break;
            }
            value = value * 10 + Number(c);
        }
        best = Math.max(best, value);
    }
    return best;
}
