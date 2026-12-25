/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function getCommon(nums1, nums2) {
    let best = -1;
    for (const a of nums1) {
        for (const b of nums2) {
            if (a === b && (best === -1 || a < best)) {
                best = a;
            }
        }
    }
    return best;
}
