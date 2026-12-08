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
            const parts = Math.ceil(x / limit);
            ops += parts - 1;
            limit = Math.floor(x / parts);
        }
    }
    return ops;
}
