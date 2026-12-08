/**
 * @param {number} n
 * @return {string}
 */
function thousandSeparator(n) {
    const s = String(n);
    let out = "";
    for (let i = 0; i < s.length; i++) {
        // A dot goes before a digit when the digits from there to the end are a multiple of three, except at the front.
        if (i > 0 && (s.length - i) % 3 === 0) {
            out += ".";
        }
        out += s[i];
    }
    return out;
}
