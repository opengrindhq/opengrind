/**
 * @param {number[]} nums
 * @return {number}
 */
function maxArrayValue(nums) {
    let best = 0;
    for (let last = 0; last < nums.length; last++) {
        let total = nums[last];
        let before = last - 1;
        while (before >= 0 && nums[before] <= total) {
            total += nums[before];
            before--;
        }
        best = Math.max(best, total);
    }
    return best;
}
