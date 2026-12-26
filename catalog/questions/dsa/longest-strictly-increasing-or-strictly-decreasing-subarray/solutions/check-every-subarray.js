/**
 * @param {number[]} nums
 * @return {number}
 */
function longestMonotonicSubarray(nums) {
    let best = 1; // a single value is always a steady stretch
    for (let start = 0; start < nums.length; start++) {
        for (let end = start + 1; end < nums.length; end++) {
            const length = end - start + 1;
            let allRise = true, allFall = true;
            for (let k = start + 1; k <= end; k++) {
                if (nums[k] <= nums[k - 1]) allRise = false;
                if (nums[k] >= nums[k - 1]) allFall = false;
            }
            const steady = allRise || allFall;
            if (steady) best = Math.max(best, length);
        }
    }
    return best;
}
