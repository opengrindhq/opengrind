/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function numberOfSubarrays(nums, k) {
    let count = 0;
    for (let start = 0; start < nums.length; start++) {
        let odd = 0;
        for (let end = start; end < nums.length; end++) {
            odd += nums[end] % 2; // how many odd numbers the piece from start to end holds
            if (odd === k) {
                count++;
            } else if (odd > k) {
                break;
            }
        }
    }
    return count;
}
