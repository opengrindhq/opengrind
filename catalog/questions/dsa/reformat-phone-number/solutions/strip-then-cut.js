/**
 * @param {string} number
 * @return {string}
 */
function reformatNumber(number) {
    const blocks = [];
    let digits = number.replace(/[^0-9]/g, "");
    while (digits.length > 4) {
        const block = digits.slice(0, 3);
        blocks.push(block);
        digits = digits.slice(3); // everything after the block becomes a new string
    }
    if (digits.length === 4) {
        // Two pairs, so no block is left with a single digit.
        blocks.push(digits.slice(0, 2), digits.slice(2));
    } else {
        blocks.push(digits);
    }
    const answer = blocks.join("-");
    return answer;
}
