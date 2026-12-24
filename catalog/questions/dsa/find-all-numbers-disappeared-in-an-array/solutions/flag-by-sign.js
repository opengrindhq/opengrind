/**
 * @param {number[]} nums
 * @return {number[]}
 */
function findDisappearedNumbers(nums) {
    const n = nums.length;
    for (let k = 0; k < n; k++) {
        const x = Math.abs(nums[k]);
        const i = x - 1;
        if (nums[i] > 0) nums[i] = -nums[i];
    }
    const missing = [];
    for (let v = 1; v <= n; v++) {
        if (nums[v - 1] > 0) missing.push(v);
    }
    return missing;
}
