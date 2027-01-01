/**
 * @param {number} n
 * @return {string}
 */
function binaryFraction(n) {
    if (n === 0) return "0";
    let bits = "";
    while (n > 0 && bits.length < 30) {
        let digit;
        const doubled = n * 2;
        if (doubled >= 1) {
            digit = "1";
            n = doubled - 1;
        } else {
            digit = "0";
            n = doubled;
        }
        bits += digit;
    }
    if (n > 0) return "ERROR";
    return "0." + bits;
}
