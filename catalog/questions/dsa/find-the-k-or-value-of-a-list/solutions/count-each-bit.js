/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function findKOr(nums, k) {
    let result = 0;
    for (let bit = 0; bit < 31; bit++) {  // every number is below 2^31
        let count = 0;
        for (const x of nums) {
            count += (x >> bit) & 1;
        }
        if (count >= k) {
            result |= 1 << bit;
        }
    }
    return result;
}
