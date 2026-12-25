/**
 * @param {number} num
 * @return {string}
 */
function convertToBase7(num) {
    if (num === 0) return "0";
    const negative = num < 0;
    let n = Math.abs(num);
    let digits = "";
    while (n > 0) {
        const digit = n % 7;  // left over once the full packs of 7 are made
        digits = digit + digits;  // in front, so nothing needs turning around
        n = Math.floor(n / 7);  // the full packs, to be packed in their turn
    }
    return (negative ? "-" : "") + digits;
}
