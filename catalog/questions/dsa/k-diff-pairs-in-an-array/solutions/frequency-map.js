/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function findPairs(nums, k) {
    const counts = new Map();
    for (const x of nums) {
        counts.set(x, (counts.get(x) || 0) + 1);
    }
    let pairs = 0;
    for (const [value, count] of counts) {
        if (k === 0) {
            // The partner is the same value, so it has to appear twice.
            if (count > 1) {
                pairs++;
            }
        } else {
            const partner = value + k;
            if (counts.has(partner)) {
                pairs++;
            }
        }
    }
    return pairs;
}
