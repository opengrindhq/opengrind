/**
 * @param {number} num
 * @return {boolean}
 */
function isArmstrong(num) {
    const digits = String(num);
    const k = digits.length;
    let total = 0;
    for (const c of digits) {
        total += Number(c) ** k;
    }
    return total === num;
}
