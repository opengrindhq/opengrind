function maxSumWithOneNegation(nums) {
    let keep = nums[0];
    let flip = -nums[0];
    let best = Math.max(keep, flip);
    for (let i = 1; i < nums.length; i++) {
        const x = nums[i];
        const newKeep = Math.max(keep + x, x);
        const newFlip = Math.max(flip + x, keep - x, -x);
        keep = newKeep;
        flip = newFlip;
        best = Math.max(best, keep, flip);
    }
    return best;
}
