/**
 * @param {number[]} nums
 * @return {number[]}
 */
function findDisappearedNumbers(nums) {
    const n = nums.length;
    const missing = [];
    for (let v = 1; v <= n; v++) {
        let i = 0;
        while (i < n && nums[i] !== v) i++;
        if (i === n) missing.push(v);
    }
    return missing;
}
