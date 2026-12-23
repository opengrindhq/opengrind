/**
 * @param {number[]} nums
 * @return {number}
 */
function firstMissingPositive(nums) {
    const n = nums.length;
    let i = 0;
    while (i < n) {
        const v = nums[i];
        // A value that belongs elsewhere goes to its own index; anything else is left alone.
        if (v >= 1 && v <= n && nums[v - 1] !== v) {
            const home = v - 1;
            [nums[i], nums[home]] = [nums[home], v];
        } else {
            i++;
        }
    }
    for (let j = 0; j < n; j++) {
        if (nums[j] !== j + 1) {
            return j + 1;
        }
    }
    return n + 1;
}
