// The times start to end - 1 share one size, the largest need among them.
function waste(nums, start, end) {
    let size = 0;
    let need = 0;
    for (let t = start; t < end; t++) {
        size = Math.max(size, nums[t]);
        need += nums[t];
    }
    return size * (end - start) - need;
}

// Least waste for the times from start on, with this many resizes left.
function least(nums, start, left) {
    const whole = waste(nums, start, nums.length);
    if (left === 0) return whole;
    let best = whole;
    for (let end = start + 1; end < nums.length; end++) {
        const first = waste(nums, start, end);
        const rest = least(nums, end, left - 1);
        const total = first + rest;
        best = Math.min(best, total);
    }
    return best;
}

/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function minSpaceWastedKResizing(nums, k) {
    return least(nums, 0, k);
}
