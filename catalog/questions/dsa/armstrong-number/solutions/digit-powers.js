/**
 * @param {number} num
 * @return {boolean}
 */
function isArmstrong(num) {
    const digits = String(num);
    const k = digits.length; // the exponent, the same for every digit
    let total = 0;
    for (const d of digits) {
        const digit = Number(d);
        const power = digit ** k;
        total += power;
    }
    return total === num;
}
