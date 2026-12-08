/**
 * @param {number[]} nums
 * @return {number}
 */
function arrayNesting(nums) {
    const n = nums.length;
    const passed = new Array(n).fill(false);
    let best = 0;
    for (let start = 0; start < n; start++) {
        if (passed[start]) continue;
        let size = 0;
        let x = start;
        while (!passed[x]) {
            passed[x] = true;
            size++;
            x = nums[x];
        }
        best = Math.max(best, size);
    }
    return best;
}
