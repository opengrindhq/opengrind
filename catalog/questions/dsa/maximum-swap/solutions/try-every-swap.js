/**
 * @param {number} num
 * @return {number}
 */
function maximumSwap(num) {
    const digits = String(num).split("");
    let best = num;
    for (let i = 0; i < digits.length; i++) {
        for (let j = i + 1; j < digits.length; j++) {
            [digits[i], digits[j]] = [digits[j], digits[i]];
            const made = Number(digits.join(""));
            best = Math.max(best, made);
            [digits[i], digits[j]] = [digits[j], digits[i]];  // put them back for the next pair
        }
    }
    return best;
}
