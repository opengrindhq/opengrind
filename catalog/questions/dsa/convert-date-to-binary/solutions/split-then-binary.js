/**
 * @param {string} date
 * @return {string}
 */
function convertDateToBinary(date) {
    const texts = [];
    for (const part of date.split("-")) {
        let rest = parseInt(part, 10);
        const digits = []; // the last digit comes first
        while (rest > 0) {
            const bit = rest % 2; // 1 when one is left over after making pairs
            digits.push(bit);
            rest = Math.floor(rest / 2); // the pairs, to be paired in their turn
        }
        texts.push(digits.reverse().join(""));
    }
    return texts.join("-");
}
