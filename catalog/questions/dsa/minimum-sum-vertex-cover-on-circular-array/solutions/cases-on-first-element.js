function minCoverSum(nums) {
    const n = nums.length;
    // First number picked: the rest is a line with free ends.
    const rest = path(nums, 1, n - 1, false, false);
    const withFirst = nums[0] + rest;
    // First number left out: both its neighbours, the ends of the line, must be picked.
    const withoutFirst = path(nums, 1, n - 1, true, true);
    return Math.min(withFirst, withoutFirst);
}

// Smallest total for nums[lo..hi] as a straight line. A forced end must be picked.
function path(nums, lo, hi, firstForced, lastForced) {
    const INF = 1000000000;
    // pick: the smallest total so far if this number is picked. leave: if it is left out.
    let pick = nums[lo];
    let leave = firstForced ? INF : 0;
    for (let i = lo + 1; i <= hi; i++) {
        const value = nums[i];
        const cheaper = Math.min(pick, leave);
        leave = pick;
        pick = cheaper + value;
    }
    return lastForced ? pick : Math.min(pick, leave);
}
