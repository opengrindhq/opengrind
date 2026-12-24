/**
 * @param {number} x
 * @param {number} y
 * @return {number}
 */
function hammingDistance(x, y) {
    // Compare the last digits of the two numbers, drop them, and go on until neither number has a 1 left.
    let distance = 0;
    while (x > 0 || y > 0) {
        const xDigit = x & 1;
        const yDigit = y & 1;
        const differs = xDigit !== yDigit ? 1 : 0;
        distance += differs;
        x >>= 1;
        y >>= 1;
    }
    return distance;
}
