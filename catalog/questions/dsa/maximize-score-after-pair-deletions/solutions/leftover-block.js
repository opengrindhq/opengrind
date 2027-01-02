/**
 * @param {number[]} nums
 * @return {number}
 */
function maxScore(nums) {
    let total = 0;
    for (const x of nums) total += x;
    const size = nums.length % 2 === 1 ? 1 : 2;  // how many elements stay at the end
    let smallest = 0;
    for (let start = 0; start + size <= nums.length; start++) {
        const end = start + size - 1;
        let block = nums[start];
        if (size === 2) block += nums[end];
        if (start === 0 || block < smallest) smallest = block;
    }
    return total - smallest;
}
