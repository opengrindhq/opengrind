/**
 * @param {number[]} nums
 * @return {number}
 */
function maxSubarrays(nums) {
    let count = 0;
    let current = -1;
    for (const x of nums) {
        current &= x;
        if (current === 0) {
            count++;
            current = -1;
        }
    }
    return Math.max(count, 1);
}
