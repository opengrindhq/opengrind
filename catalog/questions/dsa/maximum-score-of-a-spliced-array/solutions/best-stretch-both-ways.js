/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function maxScoreAfterSplice(nums1, nums2) {
    let total1 = 0, total2 = 0;
    for (let i = 0; i < nums1.length; i++) {
        total1 += nums1[i];
        total2 += nums2[i];
    }
    // run1 is the best total of nums2 - nums1 over a stretch ending here; 0 means the stretch starts over.
    let gain1 = 0, gain2 = 0, run1 = 0, run2 = 0;
    for (let i = 0; i < nums1.length; i++) {
        run1 = Math.max(0, run1 + nums2[i] - nums1[i]);
        run2 = Math.max(0, run2 + nums1[i] - nums2[i]);
        gain1 = Math.max(gain1, run1);
        gain2 = Math.max(gain2, run2);
    }
    return Math.max(total1 + gain1, total2 + gain2);
}
