/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function maxDistance(nums1, nums2) {
    let best = 0;
    for (let i = 0; i < nums1.length; i++) {
        let farthest = -1; // no partner found yet
        for (let j = i; j < nums2.length; j++) {
            if (nums1[i] <= nums2[j]) farthest = j;
        }
        const distance = farthest - i;
        best = Math.max(best, distance);
    }
    return best;
}
