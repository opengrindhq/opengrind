/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function xorAllNums(nums1, nums2) {
    let result = 0;
    if (nums2.length % 2 === 1) {
        for (const a of nums1) result ^= a;
    }
    if (nums1.length % 2 === 1) {
        for (const b of nums2) result ^= b;
    }
    return result;
}
