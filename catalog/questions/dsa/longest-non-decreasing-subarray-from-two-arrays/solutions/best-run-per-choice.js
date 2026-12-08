/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function maxNonDecreasingLength(nums1, nums2) {
    let ending1 = 1, ending2 = 1, best = 1;
    for (let i = 1; i < nums1.length; i++) {
        let next1 = 1, next2 = 1;
        if (nums1[i - 1] <= nums1[i]) next1 = Math.max(next1, ending1 + 1);
        if (nums2[i - 1] <= nums1[i]) next1 = Math.max(next1, ending2 + 1);
        if (nums1[i - 1] <= nums2[i]) next2 = Math.max(next2, ending1 + 1);
        if (nums2[i - 1] <= nums2[i]) next2 = Math.max(next2, ending2 + 1);
        ending1 = next1;
        ending2 = next2;
        best = Math.max(best, ending1, ending2);
    }
    return best;
}
