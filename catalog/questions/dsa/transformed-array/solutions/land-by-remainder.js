/**
 * @param {number[]} nums
 * @return {number[]}
 */
function constructTransformedArray(nums) {
    const n = nums.length;
    const result = [];
    for (let i = 0; i < n; i++) {
        // Adding n before the second remainder keeps the landing position non-negative.
        const landing = (((i + nums[i]) % n) + n) % n;
        result.push(nums[landing]);
    }
    return result;
}
