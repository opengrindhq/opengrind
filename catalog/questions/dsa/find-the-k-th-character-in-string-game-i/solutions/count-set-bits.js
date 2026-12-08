/**
 * @param {number} k
 * @return {string}
 */
function kthCharacter(k) {
    let x = k - 1, ones = 0;
    while (x > 0) {
        ones += x & 1;
        x >>= 1;
    }
    return String.fromCharCode(97 + (ones % 26));
}
