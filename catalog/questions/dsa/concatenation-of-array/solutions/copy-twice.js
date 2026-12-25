/**
 * @param {number[]} nums
 * @return {number[]}
 */
function getConcatenation(nums) {
    const n = nums.length;
    const ans = new Array(2 * n);
    for (let i = 0; i < n; i++) {
        const j = i + n;
        ans[i] = nums[i];
        ans[j] = nums[i];
    }
    return ans;
}
