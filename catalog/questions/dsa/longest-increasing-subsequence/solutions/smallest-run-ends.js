/**
 * @param {number[]} nums
 * @return {number}
 */
function lengthOfLis(nums) {
    // ends[k] is the smallest value that can end a rising run of length k + 1.
    const ends = [];
    for (const x of nums) {
        // Binary search for the first end that is not smaller than x.
        let lo = 0, hi = ends.length;
        while (lo < hi) {
            const mid = Math.floor((lo + hi) / 2);
            if (ends[mid] < x) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        if (lo === ends.length) {
            ends.push(x);
        } else {
            ends[lo] = x;
        }
    }
    return ends.length;
}
