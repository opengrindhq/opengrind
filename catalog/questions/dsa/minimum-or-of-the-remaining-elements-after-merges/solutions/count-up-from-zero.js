/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function minOrAfterOperations(nums, k) {
    const top = 2 ** 30 - 1;
    for (let target = 0; target <= top; target++) {
        const needed = mergesNeeded(nums, target);
        if (needed <= k) return target;
    }
    return top;
}

// Fewest merges that leave every value using only the target's bits.
function mergesNeeded(nums, target) {
    let merges = 0;
    let start = 0; // where the open piece begins
    let cur = -1; // AND of the open piece; nothing joined yet, so all bits set
    for (let i = 0; i < nums.length; i++) {
        const joined = cur & nums[i];
        const extra = joined & ~target; // bits the target does not allow
        if (extra === 0) {
            merges += i - start; // this piece becomes one value
            start = i + 1;
            cur = -1;
        } else {
            cur = joined;
        }
    }
    // Values still open at the end join the piece before them, one merge each.
    const stillOpen = nums.length - start;
    const total = merges + stillOpen;
    return total;
}
