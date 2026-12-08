/**
 * @param {number[]} a
 * @param {number[]} b
 * @return {number}
 */
function maxEqualLength(a, b) {
    let sa = 0, sb = 0;
    for (const x of a) sa += x;
    for (const y of b) sb += y;
    if (sa !== sb) return -1;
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
