/**
 * @param {number[]} nums
 * @return {number[]}
 */
function constructTransformedArray(nums) {
    const n = nums.length;
    const result = [];
    for (let i = 0; i < n; i++) {
        let left = Math.abs(nums[i]); // steps left to take
        let at = i;
        while (left > 0) {
            left--;
            if (nums[i] > 0) {
                at = at === n - 1 ? 0 : at + 1; // past the last position comes position 0
            } else {
                at = at === 0 ? n - 1 : at - 1; // before position 0 comes the last position
            }
        }
        result.push(nums[at]);
    }
    return result;
}
