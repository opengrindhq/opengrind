/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number[]}
 */
function subarrayWithGivenSum(nums, target) {
    // Maps a running total to the first position where it appears; position k means the first k values.
    const firstSeen = new Map([[0, 0]]);
    let total = 0;
    for (let end = 0; end < nums.length; end++) {
        total += nums[end];
        // Look up before storing this total, so the run found is never empty.
        if (firstSeen.has(total - target)) {
            return [firstSeen.get(total - target), end];
        }
        if (!firstSeen.has(total)) {
            firstSeen.set(total, end + 1);
        }
    }
    return [-1, -1];
}
