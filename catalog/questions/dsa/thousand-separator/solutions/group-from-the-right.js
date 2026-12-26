/**
 * @param {number} n
 * @return {string}
 */
function thousandSeparator(n) {
    const s = String(n);
    let out = "";
    for (let i = 0; i < s.length; i++) {
        const remaining = s.length - i;  // the digits from this one to the end
        const over = remaining % 3;  // what is left when groups of three are taken from the end
        // After the first digit, a group starts here when none are over. The first digit needs no dot in front.
        if (i > 0 && over === 0) {
            out += ".";
        }
        out += s[i];
    }
    return out;
}
