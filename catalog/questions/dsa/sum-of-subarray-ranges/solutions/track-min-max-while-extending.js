/**
 * @param {number[]} nums
 * @return {number}
 */
function subArrayRanges(nums) {
    const n = nums.length;
    let total = 0;
    for (let start = 0; start < n; start++) {
        let low = nums[start], high = nums[start];
        for (let end = start; end < n; end++) {
            const value = nums[end];
            low = Math.min(low, value);
            high = Math.max(high, value);
            const gap = high - low;
            total += gap;
        }
    }
    return total;
}
