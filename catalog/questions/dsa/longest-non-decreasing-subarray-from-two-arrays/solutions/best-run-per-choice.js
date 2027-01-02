/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function maxNonDecreasingLength(nums1, nums2) {
    // Longest run ending at the current position on the value from nums1, and on the value from nums2.
    let ending1 = 1, ending2 = 1, best = 1;
    for (let i = 1; i < nums1.length; i++) {
        const before1 = nums1[i - 1], before2 = nums2[i - 1];
        const lengths = [];
        for (const value of [nums1[i], nums2[i]]) {
            // A value above this one can't come before it, so it passes on no run.
            const from1 = before1 <= value ? ending1 : 0;
            const from2 = before2 <= value ? ending2 : 0;
            const earlier = Math.max(from1, from2);
            const length = earlier + 1;
            best = Math.max(best, length);
            lengths.push(length);
        }
        // Only now: both new lengths needed both old ones.
        [ending1, ending2] = lengths;
    }
    return best;
}
