/**
 * @param {number[]} nums
 * @return {number}
 */
function alternatingSubarray(nums) {
    let best = -1;
    const n = nums.length;
    let i = 0;
    while (i < n - 1) {
        const gap = nums[i + 1] - nums[i];
        if (gap !== 1) {
            i++;
            continue;
        }
        // A run starts here: the steps go up by 1, down by 1, up by 1 and so on.
        let length = 2, step = -1, j = i + 1;
        while (j + 1 < n && nums[j + 1] - nums[j] === step) {
            length++;
            step = -step;
            j++;
        }
        best = Math.max(best, length);
        i = j;
    }
    return best;
}
