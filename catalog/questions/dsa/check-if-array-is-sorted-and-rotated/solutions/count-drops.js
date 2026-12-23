/**
 * @param {number[]} nums
 * @return {boolean}
 */
function check(nums) {
    const n = nums.length;
    let drops = 0;
    for (let i = 0; i < n; i++) {
        // After the last value comes the first one: the list is read as a circle.
        const j = (i + 1) % n;
        const value = nums[i];
        const after = nums[j];
        if (value > after) {
            drops++;
        }
    }
    return drops <= 1;
}
