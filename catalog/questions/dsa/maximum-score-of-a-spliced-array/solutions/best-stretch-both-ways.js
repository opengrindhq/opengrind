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
    let run1 = 0, run2 = 0;    // what the open stretch adds to each sum, never below 0
    for (let i = 0; i < n; i++) {
        const diff1 = nums2[i] - nums1[i], diff2 = nums1[i] - nums2[i];  // what swapping this position adds to each sum
        const change1 = run1 + diff1;
        const change2 = run2 + diff2;
        run1 = Math.max(0, change1);  // below zero: drop the stretch and start fresh
        run2 = Math.max(0, change2);
        gain1 = Math.max(gain1, run1);
        gain2 = Math.max(gain2, run2);
    }
    const score1 = total1 + gain1;
    const score2 = total2 + gain2;
    return Math.max(score1, score2);
}
