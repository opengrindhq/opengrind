/**
 * @param {string[]} nums
 * @param {number} k
 * @return {string}
 */
function kthLargestNumber(nums, k) {
    // Above zero when a is the larger number, zero when they are equal, below zero when b is.
    const compare = (a, b) => {
        if (a.length !== b.length) {
            return a.length - b.length;
        }
        return a > b ? 1 : a < b ? -1 : 0;
    };

    // The answer is the largest value that at least k entries are greater than or equal to.
    let best = null;
    for (const candidate of nums) {
        let atLeast = 0;
        for (const other of nums) {
            if (compare(other, candidate) >= 0) {
                atLeast++;
            }
        }
        if (atLeast >= k && (best === null || compare(candidate, best) > 0)) {
            best = candidate;
        }
    }
    return best;
}
