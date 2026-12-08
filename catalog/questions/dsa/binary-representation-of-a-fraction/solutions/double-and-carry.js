/**
 * @param {number} n
 * @return {string}
 */
function binaryFraction(n) {
    if (n === 0) return "0";
    let bits = "";
    while (n > 0 && bits.length < 30) {
        n *= 2;
        if (n >= 1) {
            bits += "1";
            n -= 1;
        } else {
            bits += "0";
        }
    }
    if (n > 0) return "ERROR";
    return "0." + bits;
}
