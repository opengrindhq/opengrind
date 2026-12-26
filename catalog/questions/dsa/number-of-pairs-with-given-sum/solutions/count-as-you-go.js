/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number}
 */
function countPairsWithSum(nums, target) {
    const seen = new Map(); // value -> copies so far
    let count = 0;
    for (const x of nums) {
        const partner = target - x;
        // Each earlier copy of the partner makes one pair with this position.
        const matches = seen.get(partner) || 0;
        count += matches;
        // The value joins the table only after the lookup, so it never pairs with itself.
        seen.set(x, (seen.get(x) || 0) + 1);
    }
    return count;
}
