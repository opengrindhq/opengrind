/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function subarrayAndXor(nums, k) {
    const n = nums.length;
    let result = 0;
    for (let start = 0; start < n; start++) {
        let anded = -1;  // all 1s in binary, so the first & gives nums[start]
        for (let end = start; end < Math.min(n, start + k); end++) {
            anded &= nums[end];
            result ^= anded;
        }
    }
    return result;
}
