/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function findMedianSortedArrays(nums1, nums2) {
    // Search the cut in the shorter list; the cut in the longer list follows from it.
    if (nums1.length > nums2.length) [nums1, nums2] = [nums2, nums1];
    const m = nums1.length, n = nums2.length;
    const half = Math.floor((m + n + 1) / 2);
    let lo = 0, hi = m;
    while (true) {
        const i = Math.floor((lo + hi) / 2);
        const j = half - i;
        const left1 = i > 0 ? nums1[i - 1] : -Infinity;
        const right1 = i < m ? nums1[i] : Infinity;
        const left2 = j > 0 ? nums2[j - 1] : -Infinity;
        const right2 = j < n ? nums2[j] : Infinity;
        if (left1 <= right2 && left2 <= right1) {
            const left_max = Math.max(left1, left2);
            if ((m + n) % 2 === 1) return left_max;
            const right_min = Math.min(right1, right2);
            return (left_max + right_min) / 2;
        }
        if (left1 > right2) hi = i - 1;
        else lo = i + 1;
    }
}
