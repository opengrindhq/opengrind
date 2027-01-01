/**
 * @param {string} s
 * @return {string}
 */
function greatestLetter(s) {
    let best = "";
    for (let i = 0; i < s.length; i++) {
        const upper = s[i].toUpperCase();
        const other = s[i] === upper ? s[i].toLowerCase() : upper;
        const at = s.indexOf(other);
        if (at >= 0 && upper > best) best = upper;
    }
    return best;
}
