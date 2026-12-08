/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function minSum(nums1, nums2) {
    let sum1 = 0, zeros1 = 0, sum2 = 0, zeros2 = 0;
    for (const x of nums1) {
        sum1 += x;
        if (x === 0) zeros1++;
    }
    for (const x of nums2) {
        sum2 += x;
        if (x === 0) zeros2++;
    }
    // The least each list can reach: every blank takes the value 1.
    const low1 = sum1 + zeros1, low2 = sum2 + zeros2;
    if (zeros1 === 0 && zeros2 === 0) return sum1 === sum2 ? sum1 : -1;
    // A list with no blanks is fixed, so the target is its sum and the other list must be able to reach it.
    if (zeros1 === 0) return sum1 >= low2 ? sum1 : -1;
    if (zeros2 === 0) return sum2 >= low1 ? sum2 : -1;
    return Math.max(low1, low2);
}
