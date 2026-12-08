/**
 * @param {number} low
 * @param {number} high
 * @return {number[]}
 */
function sequentialDigits(low, high) {
    const result = [];
    // Lengths and first digits both go up, so the candidates come out in increasing order.
    for (let length = 1; length <= 9; length++) {
        for (let first = 1; first + length - 1 <= 9; first++) {
            let number = 0;
            for (let digit = first; digit < first + length; digit++) {
                number = number * 10 + digit;
            }
            if (number >= low && number <= high) {
                result.push(number);
            }
        }
    }
    return result;
}
