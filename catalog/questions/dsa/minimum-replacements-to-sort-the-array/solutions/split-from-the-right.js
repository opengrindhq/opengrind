/**
 * @param {number[]} nums
 * @return {number}
 */
function minimumReplacement(nums) {
    let ops = 0;
    let limit = nums[nums.length - 1];
    for (let i = nums.length - 2; i >= 0; i--) {
        const x = nums[i];
        if (x <= limit) {
            limit = x;
        } else {
            // The fewest pieces that each fit under the limit: x / limit, rounded up.
            const parts = Math.ceil(x / limit);
            const cuts = parts - 1;
            ops += cuts;
            // Cut evenly, so the smallest piece is as large as it can be.
            limit = Math.floor(x / parts);
        }
    }
    return ops;
}
