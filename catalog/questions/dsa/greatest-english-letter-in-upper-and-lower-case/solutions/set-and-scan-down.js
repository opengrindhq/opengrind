/**
 * @param {string} s
 * @return {string}
 */
function greatestLetter(s) {
    const seen = new Set(s);
    for (let code = 90; code >= 65; code--) {
        const upper = String.fromCharCode(code);
        const lower = upper.toLowerCase();
        if (seen.has(upper) && seen.has(lower)) return upper;
    }
    return "";
}
