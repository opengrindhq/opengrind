function minCoverSum(nums) {
    const n = nums.length;
    const chosen = nums[0] + path(nums, 1, n - 1, false, false);
    const skipped = path(nums, 1, n - 1, true, true);
    return Math.min(chosen, skipped);
}

// Cheapest cover of nums[from..to] as a straight line, with optional forced ends.
function path(nums, from, to, firstForced, lastForced) {
    const INF = 1000000000;
    let c = nums[from];
    let u = firstForced ? INF : 0;
    for (let i = from + 1; i <= to; i++) {
        const nc = Math.min(c, u) + nums[i];
        u = c;
        c = nc;
    }
    return lastForced ? c : Math.min(c, u);
}
