/**
 * @param {number} num
 * @param {number} k
 * @return {number}
 */
function divisorSubstrings(num, k) {
    const digits = String(num);
    let count = 0;
    for (let start = 0; start + k <= digits.length; start++) {
        const piece = Number(digits.slice(start, start + k));
        if (piece !== 0 && num % piece === 0) {
            count++;
        }
    }
    return count;
}
