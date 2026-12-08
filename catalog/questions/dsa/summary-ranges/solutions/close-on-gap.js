/**
 * @param {number[]} nums
 * @return {string[]}
 */
function summaryRanges(nums) {
    const out = [];
    let start = 0;
    for (let i = 0; i < nums.length; i++) {
        if (i + 1 === nums.length || nums[i + 1] !== nums[i] + 1) {
            const first = nums[start], last = nums[i];
            out.push(first === last ? String(first) : `${first}->${last}`);
            start = i + 1;
        }
    }
    return out;
}
