/**
 * @param {number[]} nums
 * @return {void}  Changes nums in place.
 */
function wiggleSort(nums) {
    const ordered = [...nums].sort((a, b) => a - b);
    const n = nums.length;
    let small = Math.floor((n + 1) / 2) - 1;  // next value for an even position: the largest of the smaller half
    let large = n - 1;                        // next value for an odd position: the largest of the larger half
    for (let i = 0; i < n; i++) {
        if (i % 2 === 0) nums[i] = ordered[small--];
        else nums[i] = ordered[large--];
    }
}
