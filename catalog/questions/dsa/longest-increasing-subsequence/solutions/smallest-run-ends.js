/**
 * @param {number[]} nums
 * @return {number}
 */
function lengthOfLis(nums) {
    // ends[k] is the smallest value that can end a rising run of length k + 1.
    const ends = [];
    for (const x of nums) {
        let lo = 0, hi = ends.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (ends[mid] < x) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        ends[lo] = x;
    }
    return ends.length;
}
