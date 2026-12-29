/**
 * @param {number[]} candies
 * @param {number} k
 * @return {number}
 */
function uniqueFlavorsAfterSharing(candies, k) {
    let best = 0;
    for (let start = 0; start <= candies.length - k; start++) {
        // Candies start to stop - 1 are given away.
        const stop = start + k;
        const flavors = new Set([...candies.slice(0, start), ...candies.slice(stop)]);
        const distinct = flavors.size;
        best = Math.max(best, distinct);
    }
    return best;
}
