/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function maxDistance(nums1, nums2) {
    let best = 0, j = 0;
    for (let i = 0; i < nums1.length; i++) {
        const start = Math.max(j, i); // every value before j is big enough
        j = start;
        while (j < nums2.length && nums2[j] >= nums1[i]) j++;
        const distance = j - 1 - i; // j stopped one past the farthest partner
        best = Math.max(best, distance);
    }
    return best;
}
