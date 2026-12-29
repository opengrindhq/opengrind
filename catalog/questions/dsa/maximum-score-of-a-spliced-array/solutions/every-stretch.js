/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function maxScoreAfterSplice(nums1, nums2) {
    const n = nums1.length;
    let total1 = 0, total2 = 0;
    for (let i = 0; i < n; i++) {
        total1 += nums1[i];
        total2 += nums2[i];
    }
    let gain1 = 0, gain2 = 0;  // the most either sum can gain; 0 is swapping nothing
    for (let left = 0; left < n; left++) {
        let change1 = 0, change2 = 0;
        for (let right = left; right < n; right++) {
            const diff1 = nums2[right] - nums1[right];  // what swapping this position adds to nums1's sum
            change1 += diff1;
            change2 -= diff1;
            gain1 = Math.max(gain1, change1);
            gain2 = Math.max(gain2, change2);
        }
    }
    const score1 = total1 + gain1;
    const score2 = total2 + gain2;
    return Math.max(score1, score2);
}
