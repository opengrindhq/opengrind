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
            if (count > 1) pairs++;
        } else if (counts.has(value + k)) {
            pairs++;
        }
    }
    return pairs;
}
