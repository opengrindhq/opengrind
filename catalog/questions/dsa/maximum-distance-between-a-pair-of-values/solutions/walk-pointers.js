/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function maxDistance(nums1, nums2) {
    let best = 0, j = 0;
    for (let i = 0; i < nums1.length; i++) {
        j = Math.max(j, i);
        while (j < nums2.length && nums2[j] >= nums1[i]) j++;
        best = Math.max(best, j - 1 - i);
    }
    return best;
}
