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
        digits = (n % 7) + digits;
        n = Math.floor(n / 7);
    }
    return (negative ? "-" : "") + digits;
}
