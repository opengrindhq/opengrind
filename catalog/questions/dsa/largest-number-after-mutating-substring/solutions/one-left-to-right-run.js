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
    // Map from start on, and stop before the first digit that would drop.
    for (let i = start; i < digits.length; i++) {
        const d = digits[i];
        const mapped = change[d];
        if (mapped < d) {
            break;
        }
        digits[i] = mapped;
    }
    return digits.join('');
}
