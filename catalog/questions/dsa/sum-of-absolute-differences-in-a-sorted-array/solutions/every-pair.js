/**
 * @param {number[]} nums
 * @return {number[]}
 */
function getSumAbsoluteDifferences(nums) {
    const result = [];
    for (let i = 0; i < nums.length; i++) {
        const x = nums[i];
        let total = 0;
        for (const y of nums) {
            total += Math.abs(x - y);
        }
        result.push(total);
    }
    return result;
}
