/**
 * @param {number[]} nums
 * @return {number}
 */
function sumOfMaximums(nums) {
    const n = nums.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        let largest = nums[start];
        for (let end = start; end < n; end++) {
            largest = Math.max(largest, nums[end]);
            total += largest;
        }
    }
    return total;
}
