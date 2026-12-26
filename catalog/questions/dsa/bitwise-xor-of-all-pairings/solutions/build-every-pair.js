/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function xorAllNums(nums1, nums2) {
    let result = 0;
    for (const a of nums1) {
        for (const b of nums2) result ^= a ^ b;
    }
    return result;
}
