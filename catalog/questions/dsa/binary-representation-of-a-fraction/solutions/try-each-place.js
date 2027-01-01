/**
 * @param {number} n
 * @return {string}
 */
function binaryFraction(n) {
    if (n === 0) return "0";
    let bits = "";
    let place = 0.5;  // what the first digit after the point is worth
    while (n > 0 && bits.length < 30) {
        let digit;
        if (n >= place) {
            digit = "1";
            n -= place;
        } else {
            digit = "0";
        }
        bits += digit;
        place /= 2;
    }
    if (n > 0) return "ERROR";
    return "0." + bits;
}
