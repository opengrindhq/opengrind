/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function getCommon(nums1, nums2) {
    let i = 0, j = 0;
    while (i < nums1.length && j < nums2.length) {
        const a = nums1[i], b = nums2[j];
        if (a === b) {
            return a;
        }
        // Both lists only go up, so the smaller value can't match anything left in the other list.
        if (a < b) {
            i++;
        } else {
            j++;
        }
    }
    return -1;
}
