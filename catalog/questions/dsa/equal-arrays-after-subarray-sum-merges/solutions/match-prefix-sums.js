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
    let totalA = 0, totalB = 0;
    let count = 0;
    for (const x of a) {
        totalA += x;
        seen.add(totalA);
    }
    for (const y of b) {
        totalB += y;
        if (seen.has(totalB)) count++;
    }
    return count;
}
