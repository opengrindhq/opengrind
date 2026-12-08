/**
 * @param {number[]} nums
 * @return {number[]}
 */
function numberOfPairs(nums) {
    const counts = new Map();
    for (const value of nums) {
        counts.set(value, (counts.get(value) || 0) + 1);
    }
    let pairs = 0, leftover = 0;
    for (const count of counts.values()) {
        pairs += Math.floor(count / 2);
        leftover += count % 2;
    }
    return [pairs, leftover];
}
