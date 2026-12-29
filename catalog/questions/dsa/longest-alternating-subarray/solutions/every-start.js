/**
 * @param {number[]} nums
 * @return {number}
 */
function alternatingSubarray(nums) {
    let best = -1;
    const n = nums.length;
    for (let i = 0; i < n - 1; i++) {
        // Walk right while each step is the one due: up by 1, down by 1, up by 1 and so on.
        let length = 1, step = 1, j = i;
        while (j + 1 < n && nums[j + 1] - nums[j] === step) {
            length++;
            step = -step;
            j++;
        }
        if (length > 1) {
            best = Math.max(best, length);
        }
    }
    return best;
}
