/**
 * @param {number[]} a
 * @param {number[]} b
 * @return {number}
 */
function maxEqualLength(a, b) {
    let sumA = 0, sumB = 0;
    for (const x of a) sumA += x;
    for (const y of b) sumB += y;
    if (sumA !== sumB) return -1;
    const seen = new Set();
    let total = 0;
    for (const x of a) {
        total += x;
        seen.add(total);
    }
    let count = 0;
    total = 0;
    for (const y of b) {
        total += y;
        if (seen.has(total)) count++;
    }
    return count;
}
