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
    for (let copies = 1; copies <= limit; copies++) {
        const value = Math.ceil(k / copies);  // rounded up, so copies times value reaches k
        best = Math.min(best, copies + value - 2);
    }
    return best;
}
