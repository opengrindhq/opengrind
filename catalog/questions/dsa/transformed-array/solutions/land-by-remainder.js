/**
 * @param {number[]} nums
 * @return {number[]}
 */
function constructTransformedArray(nums) {
    const n = nums.length;
    const result = [];
    for (let i = 0; i < n; i++) {
        const reach = i + nums[i]; // where the move ends if the array never wrapped
        // Adding n before the second remainder keeps the landing position non-negative.
        const landing = ((reach % n) + n) % n;
        result.push(nums[landing]);
    }
    return result;
}
