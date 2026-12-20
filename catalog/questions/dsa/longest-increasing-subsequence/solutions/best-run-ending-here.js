/**
 * @param {number[]} nums
 * @return {number}
 */
function lengthOfLis(nums) {
    // best[i] is the longest rising run that ends at nums[i]. Alone, a value is a run of 1.
    const best = new Array(nums.length).fill(1);
    for (let i = 0; i < nums.length; i++) {
        for (let j = 0; j < i; j++) {
            // Only an earlier, strictly smaller value can come just before nums[i].
            if (nums[j] < nums[i]) {
                best[i] = Math.max(best[i], best[j] + 1);
            }
        }
    }
    return Math.max(...best);
}
