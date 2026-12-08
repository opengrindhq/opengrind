/**
 * @param {number[]} code
 * @param {number} k
 * @return {number}
 */
function countEqualPairs(code, k) {
    const counts = new Map();
    let total = 0;
    for (let j = 0; j < code.length; j++) {
        if (j - k - 1 >= 0) {
            const old = code[j - k - 1];
            counts.set(old, counts.get(old) - 1);
        }
        total += counts.get(code[j]) || 0;
        counts.set(code[j], (counts.get(code[j]) || 0) + 1);
    }
    return total;
}
