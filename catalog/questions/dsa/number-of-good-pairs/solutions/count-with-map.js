/**
 * @param {number[]} nums
 * @return {number}
 */
function numIdenticalPairs(nums) {
    const seen = new Map();
    let pairs = 0;
    for (const value of nums) {
        const before = seen.get(value) || 0;
        pairs += before;
        seen.set(value, before + 1);
    }
    return pairs;
}
