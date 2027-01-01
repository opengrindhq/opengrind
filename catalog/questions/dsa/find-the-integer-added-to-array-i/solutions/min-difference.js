/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function addedInteger(nums1, nums2) {
    let low1 = nums1[0], low2 = nums2[0];
    for (let i = 1; i < nums1.length; i++) {
        const value1 = nums1[i], value2 = nums2[i];
        low1 = Math.min(low1, value1);
        low2 = Math.min(low2, value2);
    }
    return low2 - low1; // the lowest value of nums1 became the lowest value of nums2
}
