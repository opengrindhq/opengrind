/**
 * @param {number} num
 * @return {number}
 */
function maximumSwap(num) {
    const digits = String(num).split("");
    const last = new Array(10).fill(-1);
    digits.forEach((ch, i) => { last[Number(ch)] = i; });
    for (let i = 0; i < digits.length; i++) {
        const d = Number(digits[i]);
        for (let bigger = 9; bigger > d; bigger--) {
            if (last[bigger] > i) {
                [digits[i], digits[last[bigger]]] = [digits[last[bigger]], digits[i]];
                return Number(digits.join(""));
            }
        }
    }
    return num;
}
