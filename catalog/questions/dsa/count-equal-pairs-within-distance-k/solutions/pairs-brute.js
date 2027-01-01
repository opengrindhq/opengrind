/**
 * @param {number[]} code
 * @param {number} k
 * @return {number}
 */
function countEqualPairs(code, k) {
    let total = 0;
    const n = code.length;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < Math.min(n, i + k + 1); j++) {
            if (code[i] === code[j]) {
                total++;
            }
        }
    }
    return total;
}
