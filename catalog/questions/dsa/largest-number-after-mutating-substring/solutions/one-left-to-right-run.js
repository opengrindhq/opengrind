/**
 * @param {string} num
 * @param {number[]} change
 * @return {string}
 */
function maximumNumber(num, change) {
    const digits = num.split('').map(Number);
    let start = 0;
    while (start < digits.length && change[digits[start]] <= digits[start]) {
        start++;
    }
    // Map from the first improvement while the table keeps each digit the same or larger.
    for (let i = start; i < digits.length; i++) {
        const d = digits[i];
        if (change[d] < d) {
            break;
        }
        digits[i] = change[d];
    }
    return digits.join('');
}
