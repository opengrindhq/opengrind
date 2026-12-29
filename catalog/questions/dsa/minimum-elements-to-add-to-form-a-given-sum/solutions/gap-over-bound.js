/**
 * @param {number[]} nums
 * @param {number} limit
 * @param {number} goal
 * @return {number}
 */
function minElements(nums, limit, goal) {
    let total = 0;
    for (const x of nums) total += x;
    const gap = Math.abs(goal - total);
    // Dividing counts only full steps of `limit`. The spare fills up a last step that is only partly used.
    const spare = limit - 1;
    const padded = gap + spare;
    const count = Math.floor(padded / limit);
    return count;
}
