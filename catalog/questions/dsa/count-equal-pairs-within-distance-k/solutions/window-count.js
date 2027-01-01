/**
 * @param {number[]} code
 * @param {number} k
 * @return {number}
 */
function countEqualPairs(code, k) {
    const counts = new Map();
    let total = 0;
    for (let j = 0; j < code.length; j++) {
        const value = code[j];
        const gone = j - k - 1;  // the position that has just become too far back
        if (gone >= 0) {
            const old = code[gone];
            counts.set(old, counts.get(old) - 1);
        }
        const partners = counts.get(value) || 0;
        total += partners;
        counts.set(value, partners + 1);
    }
    return total;
}
