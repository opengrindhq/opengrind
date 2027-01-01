/**
 * @param {number} a
 * @param {number} b
 * @param {number} c
 * @return {number}
 */
function commonDigit(a, b, c) {
    const digitsB = String(b), digitsC = String(c);
    for (const digit of String(a)) { // the answer must be a digit of a
        const placeB = digitsB.indexOf(digit); // -1 when it isn't there
        const placeC = digitsC.indexOf(digit);
        if (placeB >= 0 && placeC >= 0) return Number(digit);
    }
    return -1;
}
