/**
 * @param {number[]} nums
 * @return {number[]}
 */
function getSumAbsoluteDifferences(nums) {
    const n = nums.length;
    const total = nums.reduce((a, b) => a + b, 0);
    const result = [];
    let leftSum = 0;
    for (let i = 0; i < n; i++) {
        const x = nums[i];
        const rightSum = total - leftSum - x;
        result.push(i * x - leftSum + rightSum - (n - i - 1) * x);
        leftSum += x;
    }
    return result;
}
