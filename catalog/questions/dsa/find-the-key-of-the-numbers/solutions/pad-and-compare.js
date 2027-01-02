/**
 * @param {number} num1
 * @param {number} num2
 * @param {number} num3
 * @return {number}
 */
function generateKey(num1, num2, num3) {
    const padded = [num1, num2, num3].map((num) => String(num).padStart(4, "0"));
    let key = "";
    for (let column = 0; column < 4; column++) {
        const digits = padded.map((text) => text[column]);
        // One-character digits compare in the same order as the numbers they stand for.
        const smallest = digits.reduce((low, digit) => (digit < low ? digit : low));
        key += smallest;
    }
    // Reading the text as an integer drops the zeros at its front.
    return parseInt(key, 10);
}
