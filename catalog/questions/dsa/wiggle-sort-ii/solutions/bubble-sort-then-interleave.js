/**
 * @param {number[]} nums
 * @return {void}  Changes nums in place.
 */
function wiggleSort(nums) {
    const n = nums.length;
    const ordered = [...nums];
    for (let end = n - 1; end > 0; end--) {
        for (let i = 0; i < end; i++) {
            if (ordered[i] > ordered[i + 1]) {
                [ordered[i], ordered[i + 1]] = [ordered[i + 1], ordered[i]];
            }
        }
    }
    const half = Math.floor((n + 1) / 2);  // how many values the smaller half holds
    let small = half - 1;
    let large = n - 1;
    for (let i = 0; i < n; i++) {
        const pick = i % 2 === 0 ? small-- : large--;  // the place in the sorted copy to take from
        nums[i] = ordered[pick];
    }
}
