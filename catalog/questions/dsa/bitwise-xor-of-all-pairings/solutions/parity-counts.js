/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function xorAllNums(nums1, nums2) {
    let result = 0;
    // Each number of nums1 has one copy for each number of nums2. Two copies cancel, so one stays only if that count is odd.
    if (nums2.length % 2 === 1) {
        for (const a of nums1) result ^= a;
    }
    // A number of nums2 has one copy for each number of nums1.
    if (nums1.length % 2 === 1) {
        for (const b of nums2) result ^= b;
    }
    return result;
}
