/**
 * @param {number} low
 * @param {number} high
 * @return {number[]}
 */
function sequentialDigits(low, high) {
    const result = [];
    for (let number = low; number <= high; number++) {
        const digits = Array.from(String(number), Number);
        let sequential = true;
        for (let i = 0; i + 1 < digits.length; i++) {
            if (digits[i + 1] !== digits[i] + 1) {
                sequential = false;
                break;
            }
        }
        if (sequential) {
            result.push(number);
        }
    }
    return result;
}
