/**
 * @param {number[]} nums
 * @return {void}  Changes nums in place.
 */
function wiggleSort(nums) {
    const ordered = [...nums].sort((a, b) => a - b);
    const n = nums.length;
    const half = Math.floor((n + 1) / 2);  // how many values the smaller half holds
    let small = half - 1;                  // next value for an even position: the largest of the smaller half
    let large = n - 1;                     // next value for an odd position: the largest of the larger half
    for (let i = 0; i < n; i++) {
        const pick = i % 2 === 0 ? small-- : large--;  // the place in the sorted copy to take from
        nums[i] = ordered[pick];
    }
}
