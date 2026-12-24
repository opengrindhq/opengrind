/**
 * @param {number} num
 * @return {number}
 */
function maximumSwap(num) {
    const digits = String(num).split("");
    const last = new Array(10).fill(-1);  // last[d] is the last position of digit d, or -1
    for (let i = 0; i < digits.length; i++) {
        const d = Number(digits[i]);
        last[d] = i;  // a later copy replaces an earlier one
    }
    for (let i = 0; i < digits.length; i++) {
        const d = Number(digits[i]);
        // Try the biggest digit first. Its last copy is the one that moves.
        for (let bigger = 9; bigger > d; bigger--) {
            const j = last[bigger];
            if (j > i) {
                [digits[i], digits[j]] = [digits[j], digits[i]];
                return Number(digits.join(""));
            }
        }
    }
    return num;
}
