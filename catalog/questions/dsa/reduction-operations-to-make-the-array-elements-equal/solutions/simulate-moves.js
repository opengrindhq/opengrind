/**
 * @param {number[]} nums
 * @return {number}
 */
function reductionOperations(nums) {
    // Make the moves exactly as the statement describes, one at a time.
    nums = [...nums];
    let moves = 0;
    while (true) {
        let largest = nums[0];
        let smallest = nums[0];
        for (const v of nums) {
            largest = Math.max(largest, v);
            smallest = Math.min(smallest, v);
        }
        if (smallest === largest) {
            return moves;
        }
        const i = nums.indexOf(largest);
        let nextValue = smallest;
        for (const v of nums) {
            if (v < largest) {
                nextValue = Math.max(nextValue, v);
            }
        }
        nums[i] = nextValue;
        moves++;
    }
}
