/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number}
 */
function countPairsWithSum(nums, target) {
    const seen = new Map();
    let count = 0;
    for (const x of nums) {
        // Earlier copies of the partner each make a pair with this position.
        count += seen.get(target - x) || 0;
        // Recorded after the lookup, so a value never pairs with itself.
        seen.set(x, (seen.get(x) || 0) + 1);
    }
    return count;
}
