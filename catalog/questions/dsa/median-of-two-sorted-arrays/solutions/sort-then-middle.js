/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function findMedianSortedArrays(nums1, nums2) {
    const merged = [...nums1, ...nums2].sort((a, b) => a - b);
    const n = merged.length;
    const mid = Math.floor(n / 2);
    if (n % 2 === 1) return merged[mid];
    return (merged[mid - 1] + merged[mid]) / 2;
}
