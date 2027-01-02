/**
 * @param {number} n
 * @param {number} limit
 * @return {number}
 */
function distributeCandies(n, limit) {
    let count = 0;
    for (let first = 0; first <= Math.min(n, limit); first++) {
        const rest = n - first;
        const low = Math.max(0, rest - limit);  // the second child needs at least this much so the third is within the limit
        const high = Math.min(rest, limit);
        if (high >= low) {
            const ways = high - low + 1;
            count += ways;
        }
    }
    return count;
}
