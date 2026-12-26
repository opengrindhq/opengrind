/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @param {number[]} nums3
 * @return {number[]}
 */
function twoOutOfThree(nums1, nums2, nums3) {
    const tally = new Map();
    for (const lst of [nums1, nums2, nums3]) {
        const distinct = new Set(lst);
        for (const x of distinct) {
            tally.set(x, (tally.get(x) || 0) + 1);
        }
    }
    const result = [];
    for (const [x, votes] of tally) {
        if (votes >= 2) result.push(x);
    }
    return result;
}
