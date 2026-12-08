/**
 * @param {string} number
 * @return {string}
 */
function reformatNumber(number) {
    let digits = number.replace(/[^0-9]/g, "");
    const blocks = [];
    while (digits.length > 4) {
        blocks.push(digits.slice(0, 3));
        digits = digits.slice(3);
    }
    if (digits.length === 4) {
        // Two pairs, so no block is left with a single digit.
        blocks.push(digits.slice(0, 2), digits.slice(2));
    } else {
        blocks.push(digits);
    }
    return blocks.join("-");
}
