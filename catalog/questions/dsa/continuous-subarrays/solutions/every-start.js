/**
 * @param {number[]} nums
 * @return {number}
 */
function continuousSubarrays(nums) {
    let total = 0;
    for (let start = 0; start < nums.length; start++) {
        let low = nums[start];
        let high = nums[start];
        let count = 0; // the runs from this start that count
        for (let end = start; end < nums.length; end++) {
            low = Math.min(low, nums[end]);
            high = Math.max(high, nums[end]);
            const span = high - low;
            if (span > 2) {
                break; // every longer run holds these two values too
            }
            count++;
        }
        total += count;
    }
    return total;
}
