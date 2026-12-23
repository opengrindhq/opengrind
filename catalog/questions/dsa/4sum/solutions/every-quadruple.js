/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number[][]}
 */
function fourSum(nums, target) {
    const found = new Map();
    const n = nums.length;
    for (let i = 0; i < n - 3; i++) {
        for (let j = i + 1; j < n - 2; j++) {
            for (let k = j + 1; k < n - 1; k++) {
                for (let m = k + 1; m < n; m++) {
                    const total = nums[i] + nums[j] + nums[k] + nums[m];
                    if (total === target) {
                        const group = [nums[i], nums[j], nums[k], nums[m]].sort((a, b) => a - b);
                        found.set(group.join(","), group); // sorted, so the same four values are kept once
                    }
                }
            }
        }
    }
    return [...found.values()];
}
