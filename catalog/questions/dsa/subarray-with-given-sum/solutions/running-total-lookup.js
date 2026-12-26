/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number[]}
 */
function subarrayWithGivenSum(nums, target) {
    // Each running total, with the position where a run right after it starts.
    const firstStart = new Map([[0, 0]]);
    let total = 0;
    for (let end = 0; end < nums.length; end++) {
        total += nums[end];
        const need = total - target;  // the total just before a run that ends here and adds up to target
        // Look up before storing this total, so the run found is never empty.
        if (firstStart.has(need)) {
            const start = firstStart.get(need);
            return [start, end];
        }
        const after = end + 1;  // where a run right after this total starts
        if (!firstStart.has(total)) {
            firstStart.set(total, after);
        }
    }
    return [-1, -1];
}
