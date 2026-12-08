function minimizeSquaredGapsAfterOneInsertion(nums) {
    let total = 0, widest = 0;
    for (let i = 1; i < nums.length; i++) {
        const gap = nums[i] - nums[i - 1];
        total += gap * gap;
        widest = Math.max(widest, Math.abs(gap));
    }
    return total - Math.floor(widest * widest / 2);
}
