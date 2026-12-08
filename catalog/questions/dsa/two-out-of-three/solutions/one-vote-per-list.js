/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @param {number[]} nums3
 * @return {number[]}
 */
function twoOutOfThree(nums1, nums2, nums3) {
    const tally = new Map();
    for (const lst of [nums1, nums2, nums3]) {
        for (const x of new Set(lst)) {
            tally.set(x, (tally.get(x) || 0) + 1);
        }
    }
    const result = [];
    for (const [value, count] of tally) {
        if (count >= 2) result.push(value);
    }
    return result;
}
