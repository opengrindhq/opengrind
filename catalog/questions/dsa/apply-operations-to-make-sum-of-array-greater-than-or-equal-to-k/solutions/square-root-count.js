/**
 * @param {number} k
 * @return {number}
 */
function minOperations(k) {
    let best = k - 1;  // one element raised to k, with no copies
    let limit = 1;
    while (limit * limit <= k) {
        limit++;
    }
    for (let count = 1; count <= limit; count++) {
        const value = Math.ceil(k / count);  // rounded up, so count times value reaches k
        const adds = value - 1;
        const copies = count - 1;
        const cost = adds + copies;
        best = Math.min(best, cost);
    }
    return best;
}
