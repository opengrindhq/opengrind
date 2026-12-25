/**
 * @param {number[]} nums
 * @return {number}
 */
function maxAscendingSum(nums) {
    const n = nums.length;
    let best = 0;
    for (let start = 0; start < n; start++) {
        for (let end = start; end < n; end++) {
            let rising = true;
            for (let k = start; k < end && rising; k++) {
                rising = nums[k] < nums[k + 1];
            }
            if (rising) {
                let total = 0;
                for (let k = start; k <= end; k++) {
                    total += nums[k];
                }
                best = Math.max(best, total);
            }
        }
    }
    return best;
}
