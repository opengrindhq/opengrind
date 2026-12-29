/**
 * @param {number[]} nums
 * @param {number} limit
 * @param {number} goal
 * @return {number}
 */
function minElements(nums, limit, goal) {
    let total = 0;
    for (const x of nums) total += x;
    let count = 0;
    while (total !== goal) {
        const missing = goal - total;
        // Append what is missing, or as much of it as the limit allows.
        const value = Math.max(-limit, Math.min(limit, missing));
        total += value;
        count++;
    }
    return count;
}
