/**
 * @param {string[]} nums
 * @param {number} k
 * @return {string}
 */
function kthLargestNumber(nums, k) {
    const ordered = [...nums].sort((a, b) => {
        if (a.length !== b.length) {
            return b.length - a.length;
        }
        return a < b ? 1 : a > b ? -1 : 0;
    });
    return ordered[k - 1];
}
