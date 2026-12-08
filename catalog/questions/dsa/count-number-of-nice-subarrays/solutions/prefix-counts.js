/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function numberOfSubarrays(nums, k) {
    const seen = new Array(nums.length + 1).fill(0);
    seen[0] = 1;
    let odd = 0;
    let count = 0;
    for (const x of nums) {
        odd += x % 2;
        if (odd >= k) {
            count += seen[odd - k];
        }
        seen[odd]++;
    }
    return count;
}
