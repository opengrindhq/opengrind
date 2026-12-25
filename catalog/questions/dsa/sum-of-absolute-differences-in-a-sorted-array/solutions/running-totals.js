/**
 * @param {number[]} nums
 * @return {number[]}
 */
function getSumAbsoluteDifferences(nums) {
    const n = nums.length;
    const total = nums.reduce((a, b) => a + b, 0);
    let leftSum = 0; // everything before position i
    const result = [];
    for (let i = 0; i < n; i++) {
        const x = nums[i];
        const rightSum = total - leftSum - x; // everything after position i
        const leftCount = i;
        const rightCount = n - i - 1;
        const leftBlock = leftCount * x;
        const rightBlock = rightCount * x;
        const leftPart = leftBlock - leftSum; // no value before i is above x
        const rightPart = rightSum - rightBlock; // no value after i is below x
        result.push(leftPart + rightPart);
        leftSum += x;
    }
    return result;
}
