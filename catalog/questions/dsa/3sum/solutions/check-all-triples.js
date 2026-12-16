/**
 * @param {number[]} nums
 * @return {number[][]}
 */
function threeSum(nums) {
    const found = new Map();
    const n = nums.length;
    for (let i = 0; i + 2 < n; i++) {
        for (let j = i + 1; j + 1 < n; j++) {
            for (let k = j + 1; k < n; k++) {
                const total = nums[i] + nums[j] + nums[k];
                if (total === 0) {
                    const triple = [nums[i], nums[j], nums[k]].sort((a, b) => a - b);
                    found.set(triple.join(","), triple); // sorted, so the same three values are kept once
                }
            }
        }
    }
    return [...found.values()];
}
