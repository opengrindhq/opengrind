/**
 * @param {number[]} nums
 * @return {number}
 */
function arrayNesting(nums) {
    let best = 0;
    for (let start = 0; start < nums.length; start++) {
        const seen = new Set();
        let x = start;
        while (!seen.has(x)) {
            seen.add(x);
            x = nums[x];
        }
        best = Math.max(best, seen.size);
    }
    return best;
}
