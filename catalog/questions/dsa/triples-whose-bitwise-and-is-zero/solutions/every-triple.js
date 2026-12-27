/**
 * @param {number[]} nums
 * @return {number}
 */
function countTriplets(nums) {
    const n = nums.length;
    let total = 0;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            const both = nums[i] & nums[j];
            for (let k = 0; k < n; k++) {
                if ((both & nums[k]) === 0) total++;
            }
        }
    }
    return total;
}
