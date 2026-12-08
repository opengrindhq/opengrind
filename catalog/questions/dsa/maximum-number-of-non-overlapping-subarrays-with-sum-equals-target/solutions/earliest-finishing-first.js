/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number}
 */
function maxNonOverlapping(nums, target) {
    let seen = new Set([0]);
    let total = 0;
    let count = 0;
    for (const x of nums) {
        total += x;
        if (seen.has(total - target)) {
            count++;
            seen = new Set();
        }
        seen.add(total);
    }
    return count;
}
