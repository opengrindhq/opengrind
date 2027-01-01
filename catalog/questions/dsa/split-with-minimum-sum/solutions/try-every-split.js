/**
 * @param {number} num
 * @return {number}
 */
function splitNum(num) {
    // Smallest digit first, so each group of digits reads as the smallest number it can make.
    const digits = String(num).split('').sort();
    // The smallest sum is never more than num itself.
    let best = num;
    // Bit i of mask says whether digit i goes to first. The last digit always goes to second.
    for (let mask = 1; mask < 1 << (digits.length - 1); mask++) {
        let first = '', second = '';
        digits.forEach((digit, i) => {
            if ((mask >> i) & 1) {
                first += digit;
            } else {
                second += digit;
            }
        });
        const total = Number(first) + Number(second);
        best = Math.min(best, total);
    }
    return best;
}
